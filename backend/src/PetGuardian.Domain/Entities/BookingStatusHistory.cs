using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>Audit trail: one row for every status change of a booking.</summary>
public class BookingStatusHistory : BaseEntity
{
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    /// <summary>Null for the very first entry (booking created).</summary>
    public BookingStatus? FromStatus { get; set; }
    public BookingStatus ToStatus { get; set; }

    /// <summary>Who made the change. Null = the system (e.g. automatic expiry).</summary>
    public Guid? ChangedById { get; set; }
    public Profile? ChangedBy { get; set; }

    public string? Reason { get; set; }
}
