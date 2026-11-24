using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reviews;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize(Policy = Policies.Onboarded)]
public sealed class ReviewsController(IReviewService reviews) : ControllerBase
{
    /// <summary>Review the other party of a completed booking (owner ↔ caregiver). Once per person.</summary>
    [HttpPost("bookings/{bookingId:guid}/reviews")]
    [ProducesResponseType<ReviewDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ReviewDto>> Create(Guid bookingId, CreateReviewRequest request, CancellationToken ct)
    {
        var review = await reviews.CreateAsync(bookingId, request, ct);
        return CreatedAtAction(nameof(ListForBooking), new { bookingId }, review);
    }

    /// <summary>The reviews of one booking. 404 unless I am its owner or caregiver.</summary>
    [HttpGet("bookings/{bookingId:guid}/reviews")]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> ListForBooking(Guid bookingId, CancellationToken ct) =>
        Ok(await reviews.ListForBookingAsync(bookingId, ct));

    /// <summary>Public reviews a user has received, newest first.</summary>
    [HttpGet("profiles/{userId:guid}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> ListForUser(
        Guid userId, [FromQuery] ReviewListQuery query, CancellationToken ct) =>
        Ok(await reviews.ListForUserAsync(userId, query, ct));
}
