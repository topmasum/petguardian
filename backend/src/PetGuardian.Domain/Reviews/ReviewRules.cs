using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Reviews;

/// <summary>When may a booking be reviewed? Pure rules, no database.</summary>
public static class ReviewRules
{
    public static readonly TimeSpan ReviewWindow = TimeSpan.FromDays(30);

    /// <summary>Only completed bookings, and only within 30 days of completion.</summary>
    public static bool CanReview(BookingStatus status, DateTimeOffset? completedAt, DateTimeOffset now) =>
        status == BookingStatus.Completed
        && (completedAt is null || now - completedAt.Value <= ReviewWindow);
}
