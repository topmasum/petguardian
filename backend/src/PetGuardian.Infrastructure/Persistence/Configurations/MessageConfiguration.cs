using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages", t =>
            t.HasCheckConstraint("ck_messages_has_content",
                "body IS NOT NULL OR attachment_path IS NOT NULL"));

        builder.Property(m => m.Body).HasMaxLength(4000);
        builder.Property(m => m.AttachmentPath).HasMaxLength(500);
        builder.Property(m => m.AttachmentContentType).HasMaxLength(100);

        builder.HasOne(m => m.Conversation)
               .WithMany(c => c.Messages)
               .HasForeignKey(m => m.ConversationId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Sender).WithMany()
               .HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.Restrict);

        // Message history, newest first
        builder.HasIndex(m => new { m.ConversationId, m.CreatedAt });
    }
}
