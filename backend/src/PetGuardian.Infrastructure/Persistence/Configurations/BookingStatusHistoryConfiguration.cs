using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class BookingStatusHistoryConfiguration : IEntityTypeConfiguration<BookingStatusHistory>
{
    public void Configure(EntityTypeBuilder<BookingStatusHistory> builder)
    {
        builder.ToTable("booking_status_history");

        builder.Property(h => h.FromStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.ToStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Reason).HasMaxLength(500);

        builder.HasOne(h => h.Booking)
               .WithMany(b => b.StatusHistory)
               .HasForeignKey(h => h.BookingId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.ChangedBy)
               .WithMany()
               .HasForeignKey(h => h.ChangedById)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => new { h.BookingId, h.CreatedAt });
    }
}
