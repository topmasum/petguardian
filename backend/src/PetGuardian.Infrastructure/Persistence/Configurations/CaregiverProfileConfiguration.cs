using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class CaregiverProfileConfiguration : IEntityTypeConfiguration<CaregiverProfile>
{
    public void Configure(EntityTypeBuilder<CaregiverProfile> builder)
    {
        builder.ToTable("caregiver_profiles", t =>
        {
            t.HasCheckConstraint("ck_caregiver_profiles_years_of_experience", "years_of_experience BETWEEN 0 AND 80");
            t.HasCheckConstraint("ck_caregiver_profiles_latitude", "latitude IS NULL OR latitude BETWEEN -90 AND 90");
            t.HasCheckConstraint("ck_caregiver_profiles_longitude", "longitude IS NULL OR longitude BETWEEN -180 AND 180");
        });

        // Shared primary key: CaregiverProfile.Id IS the Profile.Id (1:1).
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.HasOne(c => c.Profile)
               .WithOne(p => p.CaregiverProfile)
               .HasForeignKey<CaregiverProfile>(c => c.Id)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(c => c.Bio).HasMaxLength(2000).IsRequired();
        builder.Property(c => c.City).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Area).HasMaxLength(100);
        builder.Property(c => c.TimeZone).HasMaxLength(50).IsRequired();
        builder.Property(c => c.VerificationStatus).HasConversion<string>().HasMaxLength(20);

        // Search: "approved caregivers in Dhaka"
        builder.HasIndex(c => new { c.City, c.VerificationStatus });
    }
}
