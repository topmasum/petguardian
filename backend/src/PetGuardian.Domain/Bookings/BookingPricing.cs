using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Bookings;

/// <summary>Server-side price calculation. The client never sends a price.</summary>
public static class BookingPricing
{
    public static int Units(PriceUnit unit, DateTimeOffset start, DateTimeOffset end)
    {
        var hours = (end - start).TotalHours;
        return unit switch
        {
            PriceUnit.PerHour => Math.Max(1, (int)Math.Ceiling(hours)),
            PriceUnit.PerVisit => 1,
            PriceUnit.PerDay or PriceUnit.PerNight => Math.Max(1, (int)Math.Ceiling(hours / 24)),
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };
    }

    public static decimal Total(PriceUnit unit, decimal unitPrice, DateTimeOffset start, DateTimeOffset end) =>
        unitPrice * Units(unit, start, end);
}
