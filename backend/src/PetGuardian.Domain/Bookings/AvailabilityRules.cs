using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Bookings;

public readonly record struct WeeklySlot(DayOfWeek Day, TimeOnly Start, TimeOnly End);

/// <summary>Does a booking fit the caregiver's weekly schedule? Times are in the CAREGIVER's local time.</summary>
public static class AvailabilityRules
{
    public static bool FitsSchedule(PriceUnit unit, DateTime localStart, DateTime localEnd, IReadOnlyCollection<WeeklySlot> slots)
    {
        // Short services: must fit inside ONE slot on ONE day.
        if (unit is PriceUnit.PerHour or PriceUnit.PerVisit)
        {
            if (localStart.Date != localEnd.Date) return false;
            var from = TimeOnly.FromDateTime(localStart);
            var to = TimeOnly.FromDateTime(localEnd);
            return slots.Any(s => s.Day == localStart.DayOfWeek && from >= s.Start && to <= s.End);
        }

        // Multi-day services: drop-off and pick-up must both be during working hours.
        return IsWithin(localStart, slots, isEnd: false) && IsWithin(localEnd, slots, isEnd: true);
    }

    private static bool IsWithin(DateTime moment, IReadOnlyCollection<WeeklySlot> slots, bool isEnd)
    {
        var time = TimeOnly.FromDateTime(moment);
        return slots.Any(s => s.Day == moment.DayOfWeek && time >= s.Start && (isEnd ? time <= s.End : time < s.End));
    }
}
