namespace PetGuardian.Application.DTOs.Messaging;

public sealed record StartConversationRequest(Guid BookingId);

public sealed record SendMessageRequest(string? Body);

public sealed class ConversationListQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed class MessageListQuery
{
    /// <summary>Only messages older than this (for "load earlier"). Empty = newest.</summary>
    public DateTimeOffset? Before { get; set; }
    public int Limit { get; set; } = 50;
}

public sealed record ConversationSummaryDto(
    Guid Id,
    Guid? BookingId,
    Guid OtherUserId,
    string OtherUserName,
    string? LastMessage,
    DateTimeOffset? LastMessageAt,
    int UnreadCount,
    DateTimeOffset CreatedAt);

public sealed record MessageDto(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string SenderName,
    string? Body,
    DateTimeOffset CreatedAt);
