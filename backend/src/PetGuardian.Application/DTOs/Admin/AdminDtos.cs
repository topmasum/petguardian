using PetGuardian.Application.DTOs.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Admin;

// ---------- requests ----------
/// <summary>Reason is required (suspend, reject verification, hide review).</summary>
public sealed record AdminReasonRequest(string? Reason);

/// <summary>Optional note (resolve / dismiss a report).</summary>
public sealed record AdminNoteRequest(string? Note);

// ---------- list queries ----------
public sealed class AdminUserQuery : PagedQuery
{
    public UserRole? Role { get; set; }
    public bool? IsActive { get; set; }
    /// <summary>Part of the name or email.</summary>
    public string? Search { get; set; }
}

public sealed class AdminVerificationQuery : PagedQuery
{
    public VerificationStatus Status { get; set; } = VerificationStatus.Pending;
}

public sealed class AdminReviewQuery : PagedQuery
{
    public bool? Hidden { get; set; }
    public Guid? RevieweeId { get; set; }
}

public sealed class AdminReportQuery : PagedQuery
{
    public ReportStatus? Status { get; set; }
}

public sealed class AdminBookingQuery : PagedQuery
{
    public BookingStatus? Status { get; set; }
    public Guid? UserId { get; set; }
}

public sealed class AdminAuditQuery : PagedQuery
{
    public string? TargetType { get; set; }
    public Guid? TargetId { get; set; }
}

// ---------- responses ----------
public sealed record AdminStatsDto(
    int Owners,
    int Caregivers,
    int Admins,
    int NotOnboarded,
    int Suspended,
    int PendingVerifications,
    int OpenReports,
    int HiddenReviews,
    IReadOnlyDictionary<BookingStatus, int> BookingsByStatus);

public sealed record AdminUserDto(
    Guid Id,
    string Email,
    string FullName,
    UserRole? Role,
    bool IsActive,
    DateTimeOffset? SuspendedAt,
    string? SuspensionReason,
    VerificationStatus? VerificationStatus,
    decimal AverageRating,
    int ReviewCount,
    DateTimeOffset CreatedAt);

public sealed record VerificationRequestDto(
    Guid CaregiverId,
    string FullName,
    string Email,
    string? PhoneNumber,
    string City,
    string? Area,
    string Bio,
    int YearsOfExperience,
    VerificationStatus Status,
    int ActiveServices,
    int AvailabilitySlots,
    int Documents,
    DateTimeOffset UpdatedAt);

public sealed record AdminReviewDto(
    Guid Id,
    Guid BookingId,
    Guid ReviewerId,
    string ReviewerName,
    Guid RevieweeId,
    string RevieweeName,
    int Rating,
    string? Comment,
    bool IsHidden,
    string? HiddenReason,
    DateTimeOffset CreatedAt);

public sealed record AdminActionDto(
    Guid Id,
    Guid AdminId,
    string AdminName,
    AdminActionType ActionType,
    string TargetType,
    Guid TargetId,
    string? Details,
    DateTimeOffset CreatedAt);
