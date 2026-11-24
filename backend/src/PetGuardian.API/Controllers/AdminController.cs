using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Admin;
using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reports;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

/// <summary>Admin-only tools. Every change is recorded in the audit log.</summary>
[ApiController]
[Route("api/v1/admin")]
[Authorize(Policy = Policies.Admin)]
public sealed class AdminController(IAdminService admin) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<ActionResult<AdminStatsDto>> Stats(CancellationToken ct) => Ok(await admin.GetStatsAsync(ct));

    // ---------- users
    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<AdminUserDto>>> Users([FromQuery] AdminUserQuery query, CancellationToken ct) =>
        Ok(await admin.ListUsersAsync(query, ct));

    [HttpPost("users/{id:guid}/suspend")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Suspend(Guid id, AdminReasonRequest request, CancellationToken ct)
    {
        await admin.SuspendUserAsync(id, request, ct);
        return NoContent();
    }

    [HttpPost("users/{id:guid}/reactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken ct)
    {
        await admin.ReactivateUserAsync(id, ct);
        return NoContent();
    }

    // ---------- caregiver verification
    [HttpGet("verifications")]
    public async Task<ActionResult<PagedResult<VerificationRequestDto>>> Verifications(
        [FromQuery] AdminVerificationQuery query, CancellationToken ct) =>
        Ok(await admin.ListVerificationsAsync(query, ct));

    [HttpPost("caregivers/{id:guid}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
    {
        await admin.ApproveCaregiverAsync(id, ct);
        return NoContent();
    }

    [HttpPost("caregivers/{id:guid}/reject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Reject(Guid id, AdminReasonRequest request, CancellationToken ct)
    {
        await admin.RejectCaregiverAsync(id, request, ct);
        return NoContent();
    }

    // ---------- reviews
    [HttpGet("reviews")]
    public async Task<ActionResult<PagedResult<AdminReviewDto>>> Reviews([FromQuery] AdminReviewQuery query, CancellationToken ct) =>
        Ok(await admin.ListReviewsAsync(query, ct));

    [HttpPost("reviews/{id:guid}/hide")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> HideReview(Guid id, AdminReasonRequest request, CancellationToken ct)
    {
        await admin.HideReviewAsync(id, request, ct);
        return NoContent();
    }

    [HttpPost("reviews/{id:guid}/unhide")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UnhideReview(Guid id, CancellationToken ct)
    {
        await admin.UnhideReviewAsync(id, ct);
        return NoContent();
    }

    // ---------- reports
    [HttpGet("reports")]
    public async Task<ActionResult<PagedResult<ReportDto>>> Reports([FromQuery] AdminReportQuery query, CancellationToken ct) =>
        Ok(await admin.ListReportsAsync(query, ct));

    [HttpPost("reports/{id:guid}/resolve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Resolve(Guid id, AdminNoteRequest? request, CancellationToken ct)
    {
        await admin.ResolveReportAsync(id, request ?? new AdminNoteRequest(null), ct);
        return NoContent();
    }

    [HttpPost("reports/{id:guid}/dismiss")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Dismiss(Guid id, AdminNoteRequest? request, CancellationToken ct)
    {
        await admin.DismissReportAsync(id, request ?? new AdminNoteRequest(null), ct);
        return NoContent();
    }

    // ---------- monitoring
    [HttpGet("bookings")]
    public async Task<ActionResult<PagedResult<BookingSummaryDto>>> Bookings([FromQuery] AdminBookingQuery query, CancellationToken ct) =>
        Ok(await admin.ListBookingsAsync(query, ct));

    [HttpGet("audit-log")]
    public async Task<ActionResult<PagedResult<AdminActionDto>>> AuditLog([FromQuery] AdminAuditQuery query, CancellationToken ct) =>
        Ok(await admin.ListAuditLogAsync(query, ct));
}
