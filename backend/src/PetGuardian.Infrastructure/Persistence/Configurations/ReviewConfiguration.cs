using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("reviews", t =>
        {
            t.HasCheckConstraint("ck_reviews_rating", "rating BETWEEN 1 AND 5");
            t.HasCheckConstraint("ck_reviews_not_self", "reviewer_id <> reviewee_id");
        });

        builder.Property(r => r.Comment).HasMaxLength(2000);
        builder.Property(r => r.HiddenReason).HasMaxLength(500);

        builder.HasOne(r => r.Booking)
               .WithMany(b => b.Reviews)
               .HasForeignKey(r => r.BookingId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Reviewer).WithMany()
               .HasForeignKey(r => r.ReviewerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Reviewee).WithMany()
               .HasForeignKey(r => r.RevieweeId).OnDelete(DeleteBehavior.Restrict);

        // Each person reviews a booking at most once (so max 2 reviews per booking).
        builder.HasIndex(r => new { r.BookingId, r.ReviewerId }).IsUnique();

        // "Reviews about this person", newest first
        builder.HasIndex(r => new { r.RevieweeId, r.CreatedAt });
    }
}
