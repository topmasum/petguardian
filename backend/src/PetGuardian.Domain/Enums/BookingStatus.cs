namespace PetGuardian.Domain.Enums;

/// <summary>
/// Booking lifecycle:
/// Pending -> Accepted -> InProgress -> Completed
/// Pending -> Rejected | Cancelled | Expired
/// Accepted -> Cancelled
/// </summary>
public enum BookingStatus
{
    Pending,
    Accepted,
    Rejected,
    InProgress,
    Completed,
    Cancelled,
    Expired
}
