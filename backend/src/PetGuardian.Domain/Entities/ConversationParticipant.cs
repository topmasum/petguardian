namespace PetGuardian.Domain.Entities;

/// <summary>Membership of a user in a conversation, plus their read position.</summary>
public class ConversationParticipant
{
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    public Guid ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;

    public DateTimeOffset JoinedAt { get; set; }

    /// <summary>Messages created after this time are unread for this participant.</summary>
    public DateTimeOffset? LastReadAt { get; set; }
}
