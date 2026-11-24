using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Messaging;
using PetGuardian.Application.DTOs.Notifications;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.IntegrationTests.Infrastructure;

public sealed class FakeMessagingService : IMessagingService
{
    private static ConversationSummaryDto Summary(Guid id) =>
        new(id, Guid.NewGuid(), TestUsers.Caregiver, "Caregiver", "Hi", DateTimeOffset.UtcNow, 0, DateTimeOffset.UtcNow);

    public Task<(ConversationSummaryDto Conversation, bool Created)> StartAsync(StartConversationRequest request, CancellationToken ct) =>
        Task.FromResult((Summary(Guid.NewGuid()), true));
    public Task<PagedResult<ConversationSummaryDto>> ListMineAsync(ConversationListQuery query, CancellationToken ct) =>
        Task.FromResult(new PagedResult<ConversationSummaryDto>([], query.Page, query.PageSize, 0));
    public Task<IReadOnlyList<MessageDto>> ListMessagesAsync(Guid conversationId, MessageListQuery query, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<MessageDto>>([]);
    public Task<MessageDto> SendAsync(Guid conversationId, SendMessageRequest request, CancellationToken ct) =>
        Task.FromResult(new MessageDto(Guid.NewGuid(), conversationId, TestUsers.Owner, "Owner", request.Body, DateTimeOffset.UtcNow));
    public Task MarkReadAsync(Guid conversationId, CancellationToken ct) => Task.CompletedTask;
}

public sealed class FakeNotificationService : INotificationService
{
    public Task<PagedResult<NotificationDto>> ListMineAsync(NotificationListQuery query, CancellationToken ct) =>
        Task.FromResult(new PagedResult<NotificationDto>(
            [new NotificationDto(Guid.NewGuid(), NotificationType.NewMessage, "New message", "Hi", null, null, false, null, DateTimeOffset.UtcNow)],
            query.Page, query.PageSize, 1));
    public Task<UnreadCountDto> UnreadCountAsync(CancellationToken ct) => Task.FromResult(new UnreadCountDto(1));
    public Task MarkReadAsync(Guid id, CancellationToken ct) => Task.CompletedTask;
    public Task MarkAllReadAsync(CancellationToken ct) => Task.CompletedTask;
}
