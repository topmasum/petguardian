using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class CaregiverServiceConfiguration : IEntityTypeConfiguration<CaregiverService>
{
    public void Configure(EntityTypeBuilder<CaregiverService> builder)
    {
        builder.ToTable("caregiver_services", t =>
            t.HasCheckConstraint("ck_caregiver_services_price", "price >= 0"));

        builder.Property(s => s.ServiceType).HasConversion<string>().HasMaxLength(30);
        builder.Property(s => s.PriceUnit).HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.Price).HasPrecision(10, 2);
        builder.Property(s => s.Description).HasMaxLength(1000);

        builder.HasOne(s => s.Caregiver)
               .WithMany(c => c.Services)
               .HasForeignKey(s => s.CaregiverId)
               .OnDelete(DeleteBehavior.Cascade);

        // Each caregiver can list each service type only once.
        builder.HasIndex(s => new { s.CaregiverId, s.ServiceType }).IsUnique();

        // Search: "dog walking under 500 BDT"
        builder.HasIndex(s => new { s.ServiceType, s.Price });
    }
}
