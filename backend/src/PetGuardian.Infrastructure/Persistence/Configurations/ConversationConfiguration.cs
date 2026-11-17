using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");

        builder.HasOne(c => c.Booking).WithMany()
               .HasForeignKey(c => c.BookingId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.BookingId);
        builder.HasIndex(c => c.LastMessageAt);
    }
}
