using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Admin;
using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reports;
using PetGuardian.Application.Interfaces;
using PetGuardian.Application.Mappings;
using PetGuardian.Domain.Admin;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Services;

/// <summary>
/// Admin tools. Every change is written to the admin_actions audit log in the SAME save,
/// so there is never a change without a record of who made it.
/// </summary>
public sealed class AdminService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IUserAccessProvider accessProvider,
    IReviewService reviewService,
    IValidator<AdminReasonRequest> reasonValidator,
    IValidator<AdminNoteRequest> noteValidator,
    IValidator<AdminUserQuery> userQueryValidator,
    IValidator<AdminVerificationQuery> verificationQueryValidator,
    IValidator<AdminReviewQuery> reviewQueryValidator,
    IValidator<AdminReportQuery> reportQueryValidator,
    IValidator<AdminBookingQuery> bookingQueryValidator,
    IValidator<AdminAuditQuery> auditQueryValidator) : IAdminService
{
    // ================================================================ stats
    public async Task<AdminStatsDto> GetStatsAsync(CancellationToken ct)
    {
        var roles = await db.Profiles.GroupBy(p => p.Role).Select(g => new { Role = g.Key, Count = g.Count() }).ToListAsync(ct);
        var bookingCounts = await db.Bookings.GroupBy(b => b.Status).Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync(ct);

        var byStatus = Enum.GetValues<BookingStatus>().ToDictionary(
            s => s, s => bookingCounts.FirstOrDefault(b => b.Status == s)?.Count ?? 0);

        int RoleCount(UserRole? role) => roles.FirstOrDefault(r => r.Role == role)?.Count ?? 0;

        return new AdminStatsDto(
            RoleCount(UserRole.Owner),
            RoleCount(UserRole.Caregiver),
            RoleCount(UserRole.Admin),
            RoleCount(null),
            await db.Profiles.CountAsync(p => !p.IsActive, ct),
            await db.CaregiverProfiles.CountAsync(c => c.VerificationStatus == VerificationStatus.Pending, ct),
            await db.Reports.CountAsync(r => r.Status == ReportStatus.Open || r.Status == ReportStatus.UnderReview, ct),
            await db.Reviews.CountAsync(r => r.IsHidden, ct),
            byStatus);
    }

    // ================================================================ users
    public async Task<PagedResult<AdminUserDto>> ListUsersAsync(AdminUserQuery q, CancellationToken ct)
    {
        await userQueryValidator.ValidateAndThrowAsync(q, ct);

        var users = db.Profiles.AsNoTracking();
        if (q.Role is { } role) users = users.Where(p => p.Role == role);
        if (q.IsActive is { } active) users = users.Where(p => p.IsActive == active);
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = q.Search.Trim().ToLower();
            users = users.Where(p => p.FullName.ToLower().Contains(term) || p.Email.ToLower().Contains(term));
        }

        var total = await users.CountAsync(ct);
        var items = await users
            .OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(p => new AdminUserDto(
                p.Id, p.Email, p.FullName, p.Role, p.IsActive, p.SuspendedAt, p.SuspensionReason,
                p.CaregiverProfile != null ? p.CaregiverProfile.VerificationStatus : (VerificationStatus?)null,
                p.AverageRating, p.ReviewCount, p.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<AdminUserDto>(items, q.Page, q.PageSize, total);
    }

    public async Task SuspendUserAsync(Guid userId, AdminReasonRequest request, CancellationToken ct)
    {
        await reasonValidator.ValidateAndThrowAsync(request, ct);
        var adminId = currentUser.UserId;
        var reason = request.Reason!.Trim();

        var user = await db.Profiles.FirstOrDefaultAsync(p => p.Id == userId, ct)
            ?? throw new NotFoundException("User not found.");
        if (!ModerationRules.CanSuspend(adminId, userId, user.Role))
            throw new ForbiddenException("Admins cannot be suspended.");
        if (!user.IsActive)
            throw new ConflictException("This user is already suspended.");

        var now = DateTimeOffset.UtcNow;
        user.IsActive = false;
        user.SuspendedAt = now;
        user.SuspensionReason = reason;

        // Their upcoming bookings can't happen any more: cancel them and tell the other person.
        var bookings = await db.Bookings
            .Where(b => (b.OwnerId == userId || b.CaregiverId == userId) && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Accepted))
            .ToListAsync(ct);
        foreach (var b in bookings)
        {
            db.BookingStatusHistory.Add(new BookingStatusHistory
            {
                BookingId = b.Id, FromStatus = b.Status, ToStatus = BookingStatus.Cancelled,
                ChangedById = adminId, Reason = "Cancelled by PetGuardian: account suspended."
            });
            b.Status = BookingStatus.Cancelled;
            b.CancelledAt = now;
            b.CancelledById = adminId;
            b.CancellationReason = "Cancelled by PetGuardian because an account was suspended.";

            Notify(b.OwnerId == userId ? b.CaregiverId : b.OwnerId, NotificationType.BookingCancelled,
                "Booking cancelled", "A booking was cancelled by PetGuardian because the other account was suspended.", b.Id);
        }

        Notify(userId, NotificationType.AccountSuspended, "Account suspended", $"Your account was suspended. Reason: {reason}", null);
        Audit(AdminActionType.SuspendUser, "Profile", userId, $"{reason} (cancelled bookings: {bookings.Count})");

        await db.SaveChangesAsync(ct);
        accessProvider.Invalidate(userId);   // blocked on the very next request, not after the 30 s cache
    }

    public async Task ReactivateUserAsync(Guid userId, CancellationToken ct)
    {
        var user = await db.Profiles.FirstOrDefaultAsync(p => p.Id == userId, ct)
            ?? throw new NotFoundException("User not found.");
        if (user.IsActive)
            throw new ConflictException("This user is not suspended.");

        user.IsActive = true;
        user.SuspendedAt = null;
        user.SuspensionReason = null;
        Audit(AdminActionType.ReactivateUser, "Profile", userId, null);

        await db.SaveChangesAsync(ct);
        accessProvider.Invalidate(userId);
    }

    // ================================================================ caregiver verification
    public async Task<PagedResult<VerificationRequestDto>> ListVerificationsAsync(AdminVerificationQuery q, CancellationToken ct)
    {
        await verificationQueryValidator.ValidateAndThrowAsync(q, ct);

        var caregivers = db.CaregiverProfiles.AsNoTracking().Where(c => c.VerificationStatus == q.Status);
        var total = await caregivers.CountAsync(ct);
        var items = await caregivers
            .OrderBy(c => c.UpdatedAt).ThenBy(c => c.Id)   // oldest request first
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(c => new VerificationRequestDto(
                c.Id, c.Profile.FullName, c.Profile.Email, c.Profile.PhoneNumber, c.City, c.Area, c.Bio,
                c.YearsOfExperience, c.VerificationStatus,
                c.Services.Count(s => s.IsActive), c.Availability.Count(), db.CaregiverDocuments.Count(d => d.CaregiverId == c.Id),
                c.UpdatedAt))
            .ToListAsync(ct);

        return new PagedResult<VerificationRequestDto>(items, q.Page, q.PageSize, total);
    }

    public async Task ApproveCaregiverAsync(Guid caregiverId, CancellationToken ct)
    {
        var caregiver = await PendingCaregiverAsync(caregiverId, ct);
        var now = DateTimeOffset.UtcNow;

        caregiver.VerificationStatus = VerificationStatus.Approved;
        caregiver.VerifiedAt = now;
        await ReviewDocumentsAsync(caregiverId, VerificationStatus.Approved, null, now, ct);

        Notify(caregiverId, NotificationType.VerificationApproved, "You're verified!",
            "Your caregiver profile was approved. Owners can now find and book you.", null);
        Audit(AdminActionType.ApproveVerification, "CaregiverProfile", caregiverId, null);
        await db.SaveChangesAsync(ct);
    }

    public async Task RejectCaregiverAsync(Guid caregiverId, AdminReasonRequest request, CancellationToken ct)
    {
        await reasonValidator.ValidateAndThrowAsync(request, ct);
        var reason = request.Reason!.Trim();
        var caregiver = await PendingCaregiverAsync(caregiverId, ct);

        caregiver.VerificationStatus = VerificationStatus.Rejected;
        caregiver.VerifiedAt = null;
        await ReviewDocumentsAsync(caregiverId, VerificationStatus.Rejected, reason, DateTimeOffset.UtcNow, ct);

        Notify(caregiverId, NotificationType.VerificationRejected, "Verification not approved",
            $"Your profile was not approved. Reason: {reason}. You can update it and submit again.", null);
        Audit(AdminActionType.RejectVerification, "CaregiverProfile", caregiverId, reason);
        await db.SaveChangesAsync(ct);
    }

    // ================================================================ reviews
    public async Task<PagedResult<AdminReviewDto>> ListReviewsAsync(AdminReviewQuery q, CancellationToken ct)
    {
        await reviewQueryValidator.ValidateAndThrowAsync(q, ct);

        var reviews = db.Reviews.AsNoTracking();
        if (q.Hidden is { } hidden) reviews = reviews.Where(r => r.IsHidden == hidden);
        if (q.RevieweeId is { } reviewee) reviews = reviews.Where(r => r.RevieweeId == reviewee);

        var total = await reviews.CountAsync(ct);
        var items = await reviews
            .OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(r => new AdminReviewDto(
                r.Id, r.BookingId, r.ReviewerId, r.Reviewer.FullName, r.RevieweeId, r.Reviewee.FullName,
                r.Rating, r.Comment, r.IsHidden, r.HiddenReason, r.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<AdminReviewDto>(items, q.Page, q.PageSize, total);
    }

    public async Task HideReviewAsync(Guid reviewId, AdminReasonRequest request, CancellationToken ct)
    {
        await reasonValidator.ValidateAndThrowAsync(request, ct);
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct)
            ?? throw new NotFoundException("Review not found.");
        if (review.IsHidden)
            throw new ConflictException("This review is already hidden.");

        review.IsHidden = true;
        review.HiddenReason = request.Reason!.Trim();
        Audit(AdminActionType.HideReview, "Review", reviewId, review.HiddenReason);
        await db.SaveChangesAsync(ct);

        await reviewService.RecalculateRatingAsync(review.RevieweeId, ct);   // hidden reviews don't count
    }

    public async Task UnhideReviewAsync(Guid reviewId, CancellationToken ct)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct)
            ?? throw new NotFoundException("Review not found.");
        if (!review.IsHidden)
            throw new ConflictException("This review is not hidden.");

        review.IsHidden = false;
        review.HiddenReason = null;
        Audit(AdminActionType.UnhideReview, "Review", reviewId, null);
        await db.SaveChangesAsync(ct);

        await reviewService.RecalculateRatingAsync(review.RevieweeId, ct);
    }

    // ================================================================ reports
    public async Task<PagedResult<ReportDto>> ListReportsAsync(AdminReportQuery q, CancellationToken ct)
    {
        await reportQueryValidator.ValidateAndThrowAsync(q, ct);

        var reports = db.Reports.AsNoTracking();
        if (q.Status is { } status) reports = reports.Where(r => r.Status == status);

        var total = await reports.CountAsync(ct);
        var rows = await reports
            .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)   // oldest first: a queue
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(r => new { Report = r, ReporterName = r.Reporter.FullName })
            .ToListAsync(ct);

        return new PagedResult<ReportDto>(rows.Select(x => x.Report.ToDto(x.ReporterName)).ToList(), q.Page, q.PageSize, total);
    }

    public Task ResolveReportAsync(Guid reportId, AdminNoteRequest request, CancellationToken ct) =>
        CloseReportAsync(reportId, request, ReportStatus.Resolved, AdminActionType.ResolveReport, ct);

    public Task DismissReportAsync(Guid reportId, AdminNoteRequest request, CancellationToken ct) =>
        CloseReportAsync(reportId, request, ReportStatus.Dismissed, AdminActionType.DismissReport, ct);

    // ================================================================ monitoring
    public async Task<PagedResult<BookingSummaryDto>> ListBookingsAsync(AdminBookingQuery q, CancellationToken ct)
    {
        await bookingQueryValidator.ValidateAndThrowAsync(q, ct);

        var bookings = db.Bookings.AsNoTracking();
        if (q.Status is { } status) bookings = bookings.Where(b => b.Status == status);
        if (q.UserId is { } user) bookings = bookings.Where(b => b.OwnerId == user || b.CaregiverId == user);

        var total = await bookings.CountAsync(ct);
        var items = await bookings
            .OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(b => new BookingSummaryDto(
                b.Id, b.Status, b.ServiceType, b.StartsAt, b.EndsAt, b.TotalAmount,
                b.OwnerId, b.Owner.FullName, b.CaregiverId, b.Caregiver.Profile.FullName,
                b.BookingPets.Select(bp => bp.Pet.Name).ToList(),
                b.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<BookingSummaryDto>(items, q.Page, q.PageSize, total);
    }

    public async Task<PagedResult<AdminActionDto>> ListAuditLogAsync(AdminAuditQuery q, CancellationToken ct)
    {
        await auditQueryValidator.ValidateAndThrowAsync(q, ct);

        var actions = db.AdminActions.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q.TargetType)) actions = actions.Where(a => a.TargetType == q.TargetType);
        if (q.TargetId is { } target) actions = actions.Where(a => a.TargetId == target);

        var total = await actions.CountAsync(ct);
        var items = await actions
            .OrderByDescending(a => a.CreatedAt).ThenBy(a => a.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(a => new AdminActionDto(a.Id, a.AdminId, a.Admin.FullName, a.ActionType, a.TargetType, a.TargetId, a.Details, a.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<AdminActionDto>(items, q.Page, q.PageSize, total);
    }

    // ================================================================ helpers
    private async Task CloseReportAsync(Guid reportId, AdminNoteRequest request, ReportStatus to, AdminActionType action, CancellationToken ct)
    {
        await noteValidator.ValidateAndThrowAsync(request, ct);
        var report = await db.Reports.FirstOrDefaultAsync(r => r.Id == reportId, ct)
            ?? throw new NotFoundException("Report not found.");
        if (!ModerationRules.IsOpen(report.Status))
            throw new ConflictException($"This report is already {report.Status}.");

        report.Status = to;
        report.ResolvedById = currentUser.UserId;
        report.ResolvedAt = DateTimeOffset.UtcNow;
        report.ResolutionNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        Audit(action, "Report", reportId, report.ResolutionNote);
        await db.SaveChangesAsync(ct);
    }

    private async Task<CaregiverProfile> PendingCaregiverAsync(Guid caregiverId, CancellationToken ct)
    {
        var caregiver = await db.CaregiverProfiles.FirstOrDefaultAsync(c => c.Id == caregiverId, ct)
            ?? throw new NotFoundException("Caregiver not found.");
        if (caregiver.VerificationStatus != VerificationStatus.Pending)
            throw new ConflictException($"Only pending requests can be reviewed. Current status: {caregiver.VerificationStatus}.");
        return caregiver;
    }

    private async Task ReviewDocumentsAsync(Guid caregiverId, VerificationStatus status, string? reason, DateTimeOffset now, CancellationToken ct)
    {
        var docs = await db.CaregiverDocuments
            .Where(d => d.CaregiverId == caregiverId && d.Status == VerificationStatus.Pending)
            .ToListAsync(ct);
        foreach (var d in docs)
        {
            d.Status = status;
            d.ReviewedById = currentUser.UserId;
            d.ReviewedAt = now;
            d.RejectionReason = reason;
        }
    }

    private void Audit(AdminActionType type, string targetType, Guid targetId, string? details) =>
        db.AdminActions.Add(new AdminAction
        {
            AdminId = currentUser.UserId,
            ActionType = type,
            TargetType = targetType,
            TargetId = targetId,
            Details = details is { Length: > 2000 } ? details[..2000] : details
        });

    private void Notify(Guid recipientId, NotificationType type, string title, string body, Guid? bookingId) =>
        db.Notifications.Add(new Notification
        {
            RecipientId = recipientId,
            Type = type,
            Title = title,
            Body = body is { Length: > 1000 } ? body[..1000] : body,
            BookingId = bookingId
        });
}
