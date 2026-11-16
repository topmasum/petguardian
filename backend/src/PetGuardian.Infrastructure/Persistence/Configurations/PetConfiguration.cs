using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class PetConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(EntityTypeBuilder<Pet> builder)
    {
        builder.ToTable("pets", t =>
            t.HasCheckConstraint("ck_pets_weight_kg", "weight_kg IS NULL OR weight_kg > 0"));

        builder.Property(p => p.Name).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Species).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Sex).HasConversion<string>().HasMaxLength(10);
        builder.Property(p => p.Breed).HasMaxLength(100);
        builder.Property(p => p.WeightKg).HasPrecision(5, 2);
        builder.Property(p => p.PhotoPath).HasMaxLength(500);
        builder.Property(p => p.MedicalNotes).HasMaxLength(2000);
        builder.Property(p => p.BehaviorNotes).HasMaxLength(2000);

        // An owner with pets cannot be hard-deleted (pets are soft-deleted instead).
        builder.HasOne(p => p.Owner)
               .WithMany(o => o.Pets)
               .HasForeignKey(p => p.OwnerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.OwnerId);
    }
}
