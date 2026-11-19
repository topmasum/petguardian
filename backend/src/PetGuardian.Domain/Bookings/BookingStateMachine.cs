using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Bookings;

/// <summary>Which status changes are allowed. Anything not listed is forbidden.</summary>
public static class BookingStateMachine
{
    private static readonly Dictionary<BookingStatus, BookingStatus[]> Allowed = new()
    {
        [BookingStatus.Pending] = [BookingStatus.Accepted, BookingStatus.Rejected, BookingStatus.Cancelled, BookingStatus.Expired],
        [BookingStatus.Accepted] = [BookingStatus.InProgress, BookingStatus.Cancelled],
        [BookingStatus.InProgress] = [BookingStatus.Completed]
        // Rejected, Completed, Cancelled, Expired are final.
    };

    public static readonly BookingStatus[] ActiveStatuses =
        [BookingStatus.Pending, BookingStatus.Accepted, BookingStatus.InProgress];

    public static bool CanTransition(BookingStatus from, BookingStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);
}
