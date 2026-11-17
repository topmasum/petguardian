using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("reports", t =>
            t.HasCheckConstraint("ck_reports_exactly_one_target",
                "num_nonnulls(reported_profile_id, reported_review_id, reported_booking_id, reported_message_id) = 1"));

        builder.Property(r => r.Reason).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(2000);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.ResolutionNote).HasMaxLength(1000);

        builder.HasOne(r => r.Reporter).WithMany()
               .HasForeignKey(r => r.ReporterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Profile>().WithMany()
               .HasForeignKey(r => r.ReportedProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Review>().WithMany()
               .HasForeignKey(r => r.ReportedReviewId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Booking>().WithMany()
               .HasForeignKey(r => r.ReportedBookingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Message>().WithMany()
               .HasForeignKey(r => r.ReportedMessageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Profile>().WithMany()
               .HasForeignKey(r => r.ResolvedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => new { r.Status, r.CreatedAt });   // admin queue
    }
}
