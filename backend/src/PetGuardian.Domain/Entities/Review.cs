using PetGuardian.Domain.Common;

namespace PetGuardian.Domain.Entities;

/// <summary>
/// A rating left after a completed booking. Two-way: owner rates caregiver AND caregiver rates owner.
/// Each person can review a booking only once.
/// </summary>
public class Review : BaseEntity
{
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public Guid ReviewerId { get; set; }
    public Profile Reviewer { get; set; } = null!;

    public Guid RevieweeId { get; set; }
    public Profile Reviewee { get; set; } = null!;

    /// <summary>1 to 5 stars.</summary>
    public short Rating { get; set; }
    public string? Comment { get; set; }

    // Moderation (admin can hide abusive reviews)
    public bool IsHidden { get; set; }
    public string? HiddenReason { get; set; }
}
