namespace PetGuardian.Domain.Entities;

/// <summary>Link table: which pets are included in a booking (many-to-many).</summary>
public class BookingPet
{
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public Guid PetId { get; set; }
    public Pet Pet { get; set; } = null!;
}
