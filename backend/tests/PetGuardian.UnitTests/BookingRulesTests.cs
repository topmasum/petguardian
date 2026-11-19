using PetGuardian.Domain.Bookings;
using PetGuardian.Domain.Enums;

namespace PetGuardian.UnitTests;

public class BookingRulesTests
{
    // ---------- State machine ----------
    [Theory]
    [InlineData(BookingStatus.Pending, BookingStatus.Accepted, true)]
    [InlineData(BookingStatus.Pending, BookingStatus.Rejected, true)]
    [InlineData(BookingStatus.Pending, BookingStatus.Expired, true)]
    [InlineData(BookingStatus.Pending, BookingStatus.Completed, false)]
    [InlineData(BookingStatus.Accepted, BookingStatus.InProgress, true)]
    [InlineData(BookingStatus.Accepted, BookingStatus.Rejected, false)]
    [InlineData(BookingStatus.InProgress, BookingStatus.Completed, true)]
    [InlineData(BookingStatus.InProgress, BookingStatus.Cancelled, false)]
    [InlineData(BookingStatus.Completed, BookingStatus.Cancelled, false)]
    [InlineData(BookingStatus.Cancelled, BookingStatus.Accepted, false)]
    public void StateMachine_AllowsOnlyValidMoves(BookingStatus from, BookingStatus to, bool expected) =>
        Assert.Equal(expected, BookingStateMachine.CanTransition(from, to));

    // ---------- Pricing ----------
    private static readonly DateTimeOffset T0 = new(2026, 12, 6, 4, 0, 0, TimeSpan.Zero);

    [Fact]
    public void PerHour_RoundsPartialHoursUp() =>
        Assert.Equal(900m, BookingPricing.Total(PriceUnit.PerHour, 300m, T0, T0.AddHours(2.5)));

    [Fact]
    public void PerVisit_IsAlwaysOneUnit() =>
        Assert.Equal(400m, BookingPricing.Total(PriceUnit.PerVisit, 400m, T0, T0.AddHours(3)));

    [Fact]
    public void PerNight_CountsNights() =>
        Assert.Equal(3600m, BookingPricing.Total(PriceUnit.PerNight, 1200m, T0, T0.AddDays(3)));

    // ---------- Availability (Sunday 6 Dec 2026, Monday 7 Dec 2026) ----------
    private static readonly WeeklySlot[] Slots =
    [
        new(DayOfWeek.Sunday, new TimeOnly(9, 0), new TimeOnly(18, 0)),
        new(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0))
    ];

    [Fact]
    public void Hourly_InsideSlot_Fits() =>
        Assert.True(AvailabilityRules.FitsSchedule(PriceUnit.PerHour,
            new DateTime(2026, 12, 6, 10, 0, 0), new DateTime(2026, 12, 6, 12, 0, 0), Slots));

    [Fact]
    public void Hourly_PastClosingTime_DoesNotFit() =>
        Assert.False(AvailabilityRules.FitsSchedule(PriceUnit.PerHour,
            new DateTime(2026, 12, 6, 17, 0, 0), new DateTime(2026, 12, 6, 19, 0, 0), Slots));

    [Fact]
    public void Hourly_OnDayOff_DoesNotFit() =>
        Assert.False(AvailabilityRules.FitsSchedule(PriceUnit.PerHour,
            new DateTime(2026, 12, 8, 10, 0, 0), new DateTime(2026, 12, 8, 12, 0, 0), Slots));

    [Fact]
    public void Boarding_DropOffAndPickUpInHours_Fits() =>
        Assert.True(AvailabilityRules.FitsSchedule(PriceUnit.PerNight,
            new DateTime(2026, 12, 6, 10, 0, 0), new DateTime(2026, 12, 7, 17, 0, 0), Slots));

    [Fact]
    public void Boarding_PickUpOnDayOff_DoesNotFit() =>
        Assert.False(AvailabilityRules.FitsSchedule(PriceUnit.PerNight,
            new DateTime(2026, 12, 6, 10, 0, 0), new DateTime(2026, 12, 8, 10, 0, 0), Slots));
}
