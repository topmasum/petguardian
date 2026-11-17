using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class CaregiverDocumentConfiguration : IEntityTypeConfiguration<CaregiverDocument>
{
    public void Configure(EntityTypeBuilder<CaregiverDocument> builder)
    {
        builder.ToTable("caregiver_documents", t =>
            t.HasCheckConstraint("ck_caregiver_documents_file_size", "file_size_bytes > 0"));

        builder.Property(d => d.DocumentType).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.FilePath).HasMaxLength(500).IsRequired();
        builder.Property(d => d.OriginalFileName).HasMaxLength(255).IsRequired();
        builder.Property(d => d.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(d => d.RejectionReason).HasMaxLength(500);

        builder.HasOne(d => d.Caregiver).WithMany()
               .HasForeignKey(d => d.CaregiverId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Profile>().WithMany()
               .HasForeignKey(d => d.ReviewedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => d.CaregiverId);
        builder.HasIndex(d => d.Status);   // admin queue: "all pending documents"
    }
}
