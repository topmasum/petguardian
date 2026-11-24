using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Messaging;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

[ApiController]
[Route("api/v1/conversations")]
[Authorize(Policy = Policies.Onboarded)]
public sealed class ConversationsController(IMessagingService messaging) : ControllerBase
{
    /// <summary>Open the chat for a booking. 201 the first time, 200 if it already exists.</summary>
    [HttpPost]
    [ProducesResponseType<ConversationSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ConversationSummaryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ConversationSummaryDto>> Start(StartConversationRequest request, CancellationToken ct)
    {
        var (conversation, created) = await messaging.StartAsync(request, ct);
        return created
            ? CreatedAtAction(nameof(ListMessages), new { id = conversation.Id }, conversation)
            : Ok(conversation);
    }

    /// <summary>My inbox, most recent activity first, with unread counts.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<ConversationSummaryDto>>> ListMine(
        [FromQuery] ConversationListQuery query, CancellationToken ct) =>
        Ok(await messaging.ListMineAsync(query, ct));

    /// <summary>Messages, newest first. Use ?before= with the oldest createdAt to load earlier ones.</summary>
    [HttpGet("{id:guid}/messages")]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> ListMessages(
        Guid id, [FromQuery] MessageListQuery query, CancellationToken ct) =>
        Ok(await messaging.ListMessagesAsync(id, query, ct));

    [HttpPost("{id:guid}/messages")]
    [ProducesResponseType<MessageDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MessageDto>> Send(Guid id, SendMessageRequest request, CancellationToken ct)
    {
        var message = await messaging.SendAsync(id, request, ct);
        return CreatedAtAction(nameof(ListMessages), new { id }, message);
    }

    /// <summary>Mark everything in this chat as read (also clears its message notifications).</summary>
    [HttpPost("{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        await messaging.MarkReadAsync(id, ct);
        return NoContent();
    }
}
