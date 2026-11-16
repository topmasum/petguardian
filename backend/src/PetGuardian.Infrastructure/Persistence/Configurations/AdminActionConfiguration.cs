using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class AdminActionConfiguration : IEntityTypeConfiguration<AdminAction>
{
    public void Configure(EntityTypeBuilder<AdminAction> builder)
    {
        builder.ToTable("admin_actions");

        builder.Property(a => a.ActionType).HasConversion<string>().HasMaxLength(40);
        builder.Property(a => a.TargetType).HasMaxLength(50).IsRequired();
        builder.Property(a => a.Details).HasMaxLength(2000);

        builder.HasOne(a => a.Admin).WithMany()
               .HasForeignKey(a => a.AdminId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new { a.TargetType, a.TargetId });   // "history of this user"
        builder.HasIndex(a => new { a.AdminId, a.CreatedAt });
    }
}
