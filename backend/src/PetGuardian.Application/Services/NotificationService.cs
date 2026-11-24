using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Notifications;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.Application.Services;

/// <summary>My in-app notifications. They are created by other services (bookings, reviews, chat).</summary>
public sealed class NotificationService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IValidator<NotificationListQuery> listValidator) : INotificationService
{
    public async Task<PagedResult<NotificationDto>> ListMineAsync(NotificationListQuery query, CancellationToken ct)
    {
        await listValidator.ValidateAndThrowAsync(query, ct);
        var me = currentUser.UserId;

        var mine = db.Notifications.AsNoTracking().Where(n => n.RecipientId == me);
        if (query.UnreadOnly)
        {
            mine = mine.Where(n => n.ReadAt == null);
        }

        var total = await mine.CountAsync(ct);
        var items = await mine
            .OrderByDescending(n => n.CreatedAt).ThenBy(n => n.Id)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(n => new NotificationDto(
                n.Id, n.Type, n.Title, n.Body, n.BookingId, n.ConversationId, n.ReadAt != null, n.ReadAt, n.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<NotificationDto>(items, query.Page, query.PageSize, total);
    }

    public async Task<UnreadCountDto> UnreadCountAsync(CancellationToken ct)
    {
        var me = currentUser.UserId;
        return new UnreadCountDto(await db.Notifications.CountAsync(n => n.RecipientId == me && n.ReadAt == null, ct));
    }

    public async Task MarkReadAsync(Guid id, CancellationToken ct)
    {
        var me = currentUser.UserId;
        var notification = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.RecipientId == me, ct)
            ?? throw new NotFoundException("Notification not found.");

        if (notification.ReadAt is null)   // idempotent: reading twice is fine
        {
            notification.ReadAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task MarkAllReadAsync(CancellationToken ct)
    {
        var me = currentUser.UserId;
        var now = DateTimeOffset.UtcNow;

        var unread = await db.Notifications.Where(n => n.RecipientId == me && n.ReadAt == null).ToListAsync(ct);
        if (unread.Count == 0) return;

        foreach (var n in unread)
        {
            n.ReadAt = now;
        }
        await db.SaveChangesAsync(ct);
    }
}
