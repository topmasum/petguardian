using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings", t =>
        {
            t.HasCheckConstraint("ck_bookings_time_range", "ends_at > starts_at");
            t.HasCheckConstraint("ck_bookings_unit_price", "unit_price >= 0");
            t.HasCheckConstraint("ck_bookings_total_amount", "total_amount >= 0");
        });

        builder.Property(b => b.ServiceType).HasConversion<string>().HasMaxLength(30);
        builder.Property(b => b.PriceUnit).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.UnitPrice).HasPrecision(10, 2);
        builder.Property(b => b.TotalAmount).HasPrecision(12, 2);
        builder.Property(b => b.OwnerNotes).HasMaxLength(1000);
        builder.Property(b => b.CancellationReason).HasMaxLength(500);

        // Optimistic concurrency using PostgreSQL's built-in xmin column.
        builder.Property(b => b.Version).IsRowVersion();

        // Bookings are history: never delete them through a parent.
        builder.HasOne(b => b.Owner).WithMany()
               .HasForeignKey(b => b.OwnerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Caregiver).WithMany()
               .HasForeignKey(b => b.CaregiverId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Service).WithMany()
               .HasForeignKey(b => b.ServiceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Profile>().WithMany()
               .HasForeignKey(b => b.CancelledById).OnDelete(DeleteBehavior.Restrict);

        // "My bookings" for owners and caregivers, newest first
        builder.HasIndex(b => new { b.OwnerId, b.StartsAt });
        builder.HasIndex(b => new { b.CaregiverId, b.Status, b.StartsAt });

        // NOTE: the no-overlap EXCLUDE constraint is added with raw SQL in the migration.
    }
}
