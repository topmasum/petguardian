using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class BookingPetConfiguration : IEntityTypeConfiguration<BookingPet>
{
    public void Configure(EntityTypeBuilder<BookingPet> builder)
    {
        builder.ToTable("booking_pets");

        // Composite primary key: the same pet can't be added to the same booking twice.
        builder.HasKey(bp => new { bp.BookingId, bp.PetId });

        builder.HasOne(bp => bp.Booking)
               .WithMany(b => b.BookingPets)
               .HasForeignKey(bp => bp.BookingId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bp => bp.Pet)
               .WithMany()
               .HasForeignKey(bp => bp.PetId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(bp => bp.PetId);
    }
}
