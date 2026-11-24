using PetGuardian.Application.DTOs.Admin;
using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reports;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.IntegrationTests.Infrastructure;

public sealed class FakeAdminService : IAdminService
{
    private static PagedResult<T> Empty<T>(PagedQuery q) => new([], q.Page, q.PageSize, 0);

    public Task<AdminStatsDto> GetStatsAsync(CancellationToken ct) =>
        Task.FromResult(new AdminStatsDto(1, 1, 1, 0, 0, 0, 0, 0, new Dictionary<BookingStatus, int>()));
    public Task<PagedResult<AdminUserDto>> ListUsersAsync(AdminUserQuery q, CancellationToken ct) => Task.FromResult(Empty<AdminUserDto>(q));
    public Task SuspendUserAsync(Guid userId, AdminReasonRequest request, CancellationToken ct) => Task.CompletedTask;
    public Task ReactivateUserAsync(Guid userId, CancellationToken ct) => Task.CompletedTask;
    public Task<PagedResult<VerificationRequestDto>> ListVerificationsAsync(AdminVerificationQuery q, CancellationToken ct) => Task.FromResult(Empty<VerificationRequestDto>(q));
    public Task ApproveCaregiverAsync(Guid caregiverId, CancellationToken ct) => Task.CompletedTask;
    public Task RejectCaregiverAsync(Guid caregiverId, AdminReasonRequest request, CancellationToken ct) => Task.CompletedTask;
    public Task<PagedResult<AdminReviewDto>> ListReviewsAsync(AdminReviewQuery q, CancellationToken ct) => Task.FromResult(Empty<AdminReviewDto>(q));
    public Task HideReviewAsync(Guid reviewId, AdminReasonRequest request, CancellationToken ct) => Task.CompletedTask;
    public Task UnhideReviewAsync(Guid reviewId, CancellationToken ct) => Task.CompletedTask;
    public Task<PagedResult<ReportDto>> ListReportsAsync(AdminReportQuery q, CancellationToken ct) => Task.FromResult(Empty<ReportDto>(q));
    public Task ResolveReportAsync(Guid reportId, AdminNoteRequest request, CancellationToken ct) => Task.CompletedTask;
    public Task DismissReportAsync(Guid reportId, AdminNoteRequest request, CancellationToken ct) => Task.CompletedTask;
    public Task<PagedResult<BookingSummaryDto>> ListBookingsAsync(AdminBookingQuery q, CancellationToken ct) => Task.FromResult(Empty<BookingSummaryDto>(q));
    public Task<PagedResult<AdminActionDto>> ListAuditLogAsync(AdminAuditQuery q, CancellationToken ct) => Task.FromResult(Empty<AdminActionDto>(q));
}

public sealed class FakeReportService : IReportService
{
    public Task<ReportDto> CreateAsync(CreateReportRequest request, CancellationToken ct) =>
        Task.FromResult(new ReportDto(Guid.NewGuid(), TestUsers.Owner, "Owner", request.TargetType ?? ReportTargetType.Profile,
            request.TargetId, request.Reason ?? "", request.Description, ReportStatus.Open, null, null, null, DateTimeOffset.UtcNow));
}
