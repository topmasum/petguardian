using PetGuardian.Application.DTOs.Admin;
using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reports;

namespace PetGuardian.Application.Interfaces;

public interface IAdminService
{
    Task<AdminStatsDto> GetStatsAsync(CancellationToken ct);

    Task<PagedResult<AdminUserDto>> ListUsersAsync(AdminUserQuery query, CancellationToken ct);
    Task SuspendUserAsync(Guid userId, AdminReasonRequest request, CancellationToken ct);
    Task ReactivateUserAsync(Guid userId, CancellationToken ct);

    Task<PagedResult<VerificationRequestDto>> ListVerificationsAsync(AdminVerificationQuery query, CancellationToken ct);
    Task ApproveCaregiverAsync(Guid caregiverId, CancellationToken ct);
    Task RejectCaregiverAsync(Guid caregiverId, AdminReasonRequest request, CancellationToken ct);

    Task<PagedResult<AdminReviewDto>> ListReviewsAsync(AdminReviewQuery query, CancellationToken ct);
    Task HideReviewAsync(Guid reviewId, AdminReasonRequest request, CancellationToken ct);
    Task UnhideReviewAsync(Guid reviewId, CancellationToken ct);

    Task<PagedResult<ReportDto>> ListReportsAsync(AdminReportQuery query, CancellationToken ct);
    Task ResolveReportAsync(Guid reportId, AdminNoteRequest request, CancellationToken ct);
    Task DismissReportAsync(Guid reportId, AdminNoteRequest request, CancellationToken ct);

    Task<PagedResult<BookingSummaryDto>> ListBookingsAsync(AdminBookingQuery query, CancellationToken ct);
    Task<PagedResult<AdminActionDto>> ListAuditLogAsync(AdminAuditQuery query, CancellationToken ct);
}
