using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class CaregiverAvailabilityConfiguration : IEntityTypeConfiguration<CaregiverAvailability>
{
    public void Configure(EntityTypeBuilder<CaregiverAvailability> builder)
    {
        builder.ToTable("caregiver_availability", t =>
            t.HasCheckConstraint("ck_caregiver_availability_time_range", "end_time > start_time"));

        builder.Property(a => a.DayOfWeek).HasConversion<string>().HasMaxLength(10);

        builder.HasOne(a => a.Caregiver)
               .WithMany(c => c.Availability)
               .HasForeignKey(a => a.CaregiverId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => new { a.CaregiverId, a.DayOfWeek });
    }
}
