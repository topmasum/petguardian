using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

[ApiController]
[Route("api/v1/bookings")]
public sealed class BookingsController(IBookingService bookings) : ControllerBase
{
    /// <summary>Owner requests a booking. The server calculates the price.</summary>
    [HttpPost]
    [Authorize(Policy = Policies.Owner)]
    [ProducesResponseType<BookingDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<BookingDetailDto>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        var booking = await bookings.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    /// <summary>My bookings (as owner or as caregiver, depending on my role).</summary>
    [HttpGet]
    [Authorize(Policy = Policies.Onboarded)]
    public async Task<ActionResult<PagedResult<BookingSummaryDto>>> ListMine(
        [FromQuery] BookingListQuery query, CancellationToken ct) =>
        Ok(await bookings.ListMineAsync(query, ct));

    /// <summary>One booking. 404 unless I am its owner or caregiver.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Policies.Onboarded)]
    public async Task<ActionResult<BookingDetailDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await bookings.GetAsync(id, ct));

    [HttpPost("{id:guid}/accept")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<BookingDetailDto>> Accept(Guid id, CancellationToken ct) =>
        Ok(await bookings.AcceptAsync(id, ct));

    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<BookingDetailDto>> Reject(Guid id, ReasonRequest? request, CancellationToken ct) =>
        Ok(await bookings.RejectAsync(id, request?.Reason, ct));

    [HttpPost("{id:guid}/start")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<BookingDetailDto>> Start(Guid id, CancellationToken ct) =>
        Ok(await bookings.StartAsync(id, ct));

    [HttpPost("{id:guid}/complete")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<BookingDetailDto>> Complete(Guid id, CancellationToken ct) =>
        Ok(await bookings.CompleteAsync(id, ct));

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = Policies.Onboarded)]
    public async Task<ActionResult<BookingDetailDto>> Cancel(Guid id, ReasonRequest? request, CancellationToken ct) =>
        Ok(await bookings.CancelAsync(id, request?.Reason, ct));
}
