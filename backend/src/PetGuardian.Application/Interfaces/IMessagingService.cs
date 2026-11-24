using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Messaging;

namespace PetGuardian.Application.Interfaces;

public interface IMessagingService
{
    /// <summary>Returns the booking's conversation, creating it the first time (Created = true).</summary>
    Task<(ConversationSummaryDto Conversation, bool Created)> StartAsync(StartConversationRequest request, CancellationToken ct);
    Task<PagedResult<ConversationSummaryDto>> ListMineAsync(ConversationListQuery query, CancellationToken ct);
    Task<IReadOnlyList<MessageDto>> ListMessagesAsync(Guid conversationId, MessageListQuery query, CancellationToken ct);
    Task<MessageDto> SendAsync(Guid conversationId, SendMessageRequest request, CancellationToken ct);
    Task MarkReadAsync(Guid conversationId, CancellationToken ct);
}
