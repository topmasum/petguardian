using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class CaregiverTimeOffConfiguration : IEntityTypeConfiguration<CaregiverTimeOff>
{
    public void Configure(EntityTypeBuilder<CaregiverTimeOff> builder)
    {
        builder.ToTable("caregiver_time_off", t =>
            t.HasCheckConstraint("ck_caregiver_time_off_range", "ends_at > starts_at"));

        builder.Property(t => t.Reason).HasMaxLength(500);

        builder.HasOne(t => t.Caregiver)
               .WithMany(c => c.TimeOff)
               .HasForeignKey(t => t.CaregiverId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => new { t.CaregiverId, t.StartsAt });
    }
}
