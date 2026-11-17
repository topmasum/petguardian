using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence.Configurations;

public class ConversationParticipantConfiguration : IEntityTypeConfiguration<ConversationParticipant>
{
    public void Configure(EntityTypeBuilder<ConversationParticipant> builder)
    {
        builder.ToTable("conversation_participants");

        // Composite key: a user can be in a conversation only once.
        builder.HasKey(p => new { p.ConversationId, p.ProfileId });

        builder.HasOne(p => p.Conversation)
               .WithMany(c => c.Participants)
               .HasForeignKey(p => p.ConversationId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Profile).WithMany()
               .HasForeignKey(p => p.ProfileId).OnDelete(DeleteBehavior.Restrict);

        // "All conversations I'm in"
        builder.HasIndex(p => p.ProfileId);
    }
}
