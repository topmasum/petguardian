using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>
/// A booking request from an owner to a caregiver for one service and time period.
/// Price details are copied at creation time so later price changes don't affect it.
/// </summary>
public class Booking : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Profile Owner { get; set; } = null!;

    public Guid CaregiverId { get; set; }
    public CaregiverProfile Caregiver { get; set; } = null!;

    public Guid ServiceId { get; set; }
    public CaregiverService Service { get; set; } = null!;

    // Snapshot of the service at booking time
    public ServiceType ServiceType { get; set; }
    public decimal UnitPrice { get; set; }
    public PriceUnit PriceUnit { get; set; }
    public decimal TotalAmount { get; set; }

    /// <summary>Start of the booked period (UTC). Included.</summary>
    public DateTimeOffset StartsAt { get; set; }

    /// <summary>End of the booked period (UTC). Not included, so back-to-back bookings are allowed.</summary>
    public DateTimeOffset EndsAt { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public string? OwnerNotes { get; set; }

    // Lifecycle timestamps
    public DateTimeOffset? RespondedAt { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
    public Guid? CancelledById { get; set; }
    public string? CancellationReason { get; set; }

    /// <summary>Concurrency token, mapped to PostgreSQL's hidden xmin column.</summary>
    public uint Version { get; set; }

    public ICollection<BookingPet> BookingPets { get; set; } = [];
    public ICollection<BookingStatusHistory> StatusHistory { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
