using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Messaging;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Services;

/// <summary>
/// Chat between the owner and caregiver of a booking. All writes go through here;
/// the frontend gets live updates from Supabase Realtime (read-only RLS policies).
/// </summary>
public sealed class MessagingService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IValidator<StartConversationRequest> startValidator,
    IValidator<SendMessageRequest> sendValidator,
    IValidator<ConversationListQuery> listValidator,
    IValidator<MessageListQuery> messageListValidator) : IMessagingService
{
    public async Task<(ConversationSummaryDto Conversation, bool Created)> StartAsync(
        StartConversationRequest request, CancellationToken ct)
    {
        await startValidator.ValidateAndThrowAsync(request, ct);
        var me = currentUser.UserId;

        // Only the owner or caregiver of the booking may open its chat.
        var booking = await db.Bookings.AsNoTracking()
            .Where(b => b.Id == request.BookingId && (b.OwnerId == me || b.CaregiverId == me))
            .Select(b => new { b.Id, b.OwnerId, b.CaregiverId })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Booking not found.");

        var existingId = await db.Conversations
            .Where(c => c.BookingId == booking.Id)
            .OrderBy(c => c.CreatedAt)
            .Select(c => (Guid?)c.Id)
            .FirstOrDefaultAsync(ct);

        if (existingId is { } id)
            return (await GetSummaryAsync(id, ct), false);

        var now = DateTimeOffset.UtcNow;
        var conversation = new Conversation { BookingId = booking.Id };
        conversation.Participants.Add(new ConversationParticipant { ProfileId = booking.OwnerId, JoinedAt = now });
        conversation.Participants.Add(new ConversationParticipant { ProfileId = booking.CaregiverId, JoinedAt = now });
        db.Conversations.Add(conversation);
        await db.SaveChangesAsync(ct);

        return (await GetSummaryAsync(conversation.Id, ct), true);
    }

    public async Task<PagedResult<ConversationSummaryDto>> ListMineAsync(ConversationListQuery query, CancellationToken ct)
    {
        await listValidator.ValidateAndThrowAsync(query, ct);
        var me = currentUser.UserId;
        var mine = db.ConversationParticipants.AsNoTracking().Where(p => p.ProfileId == me);

        var total = await mine.CountAsync(ct);
        var items = await mine
            .OrderByDescending(p => p.Conversation.LastMessageAt ?? p.Conversation.CreatedAt).ThenBy(p => p.ConversationId)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(ToSummary(me))
            .ToListAsync(ct);

        return new PagedResult<ConversationSummaryDto>(items, query.Page, query.PageSize, total);
    }

    public async Task<IReadOnlyList<MessageDto>> ListMessagesAsync(Guid conversationId, MessageListQuery query, CancellationToken ct)
    {
        await messageListValidator.ValidateAndThrowAsync(query, ct);
        await EnsureParticipantAsync(conversationId, ct);

        var messages = db.Messages.AsNoTracking().Where(m => m.ConversationId == conversationId);
        if (query.Before is { } before)
        {
            var cutoff = before.ToUniversalTime();
            messages = messages.Where(m => m.CreatedAt < cutoff);
        }

        // Newest first; the frontend reverses for display and passes the oldest createdAt as "before".
        return await messages
            .OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
            .Take(query.Limit)
            .Select(m => new MessageDto(m.Id, m.ConversationId, m.SenderId, m.Sender.FullName, m.Body, m.CreatedAt))
            .ToListAsync(ct);
    }

    public async Task<MessageDto> SendAsync(Guid conversationId, SendMessageRequest request, CancellationToken ct)
    {
        await sendValidator.ValidateAndThrowAsync(request, ct);
        var me = currentUser.UserId;

        var conversation = await db.Conversations
            .Include(c => c.Participants)
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.Participants.Any(p => p.ProfileId == me), ct)
            ?? throw new NotFoundException("Conversation not found.");

        var now = DateTimeOffset.UtcNow;
        var message = new Message { ConversationId = conversationId, SenderId = me, Body = request.Body!.Trim() };
        db.Messages.Add(message);

        conversation.LastMessageAt = now;
        foreach (var participant in conversation.Participants)
        {
            if (participant.ProfileId == me)
            {
                participant.LastReadAt = now;   // my own message is never unread for me
            }
            else
            {
                await NotifyAsync(participant.ProfileId, conversationId, ct);
            }
        }

        await db.SaveChangesAsync(ct);

        return await db.Messages.AsNoTracking()
            .Where(m => m.Id == message.Id)
            .Select(m => new MessageDto(m.Id, m.ConversationId, m.SenderId, m.Sender.FullName, m.Body, m.CreatedAt))
            .FirstAsync(ct);
    }

    public async Task MarkReadAsync(Guid conversationId, CancellationToken ct)
    {
        var me = currentUser.UserId;
        var participant = await db.ConversationParticipants
            .FirstOrDefaultAsync(p => p.ConversationId == conversationId && p.ProfileId == me, ct)
            ?? throw new NotFoundException("Conversation not found.");

        participant.LastReadAt = DateTimeOffset.UtcNow;

        // Clear this chat's unread message notifications too.
        var notifications = await db.Notifications
            .Where(n => n.RecipientId == me && n.ConversationId == conversationId && n.ReadAt == null)
            .ToListAsync(ct);
        foreach (var n in notifications)
        {
            n.ReadAt = participant.LastReadAt;
        }

        await db.SaveChangesAsync(ct);
    }

    // ------------------------------------------------------------------ helpers

    /// <summary>One notification per chat until it is read, so a burst of messages doesn't spam.</summary>
    private async Task NotifyAsync(Guid recipientId, Guid conversationId, CancellationToken ct)
    {
        var alreadyNotified = await db.Notifications.AnyAsync(
            n => n.RecipientId == recipientId && n.ConversationId == conversationId
                 && n.Type == NotificationType.NewMessage && n.ReadAt == null, ct);
        if (alreadyNotified) return;

        var senderName = await db.Profiles.Where(p => p.Id == currentUser.UserId).Select(p => p.FullName).FirstAsync(ct);
        db.Notifications.Add(new Notification
        {
            RecipientId = recipientId,
            Type = NotificationType.NewMessage,
            Title = "New message",
            Body = $"{senderName} sent you a message.",
            ConversationId = conversationId
        });
    }

    private async Task EnsureParticipantAsync(Guid conversationId, CancellationToken ct)
    {
        var me = currentUser.UserId;
        var ok = await db.ConversationParticipants.AnyAsync(p => p.ConversationId == conversationId && p.ProfileId == me, ct);
        if (!ok) throw new NotFoundException("Conversation not found.");
    }

    private async Task<ConversationSummaryDto> GetSummaryAsync(Guid conversationId, CancellationToken ct)
    {
        var me = currentUser.UserId;
        return await db.ConversationParticipants.AsNoTracking()
            .Where(p => p.ProfileId == me && p.ConversationId == conversationId)
            .Select(ToSummary(me))
            .FirstAsync(ct);
    }

    /// <summary>An inbox row as seen by "me": the other person, last message and my unread count.</summary>
    private static Expression<Func<ConversationParticipant, ConversationSummaryDto>> ToSummary(Guid me) =>
        p => new ConversationSummaryDto(
                p.ConversationId,
                p.Conversation.BookingId,
                p.Conversation.Participants.Where(o => o.ProfileId != me).Select(o => o.ProfileId).FirstOrDefault(),
                p.Conversation.Participants.Where(o => o.ProfileId != me).Select(o => o.Profile.FullName).FirstOrDefault() ?? "",
                p.Conversation.Messages.OrderByDescending(m => m.CreatedAt).Select(m => m.Body).FirstOrDefault(),
                p.Conversation.LastMessageAt,
                p.Conversation.Messages.Count(m => m.SenderId != me && (p.LastReadAt == null || m.CreatedAt > p.LastReadAt)),
                p.Conversation.CreatedAt);
}
