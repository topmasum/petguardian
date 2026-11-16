using PetGuardian.Domain.Common;

namespace PetGuardian.Domain.Entities;

/// <summary>A chat message. Must have text, an attachment, or both.</summary>
public class Message : BaseEntity
{
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    public Guid SenderId { get; set; }
    public Profile Sender { get; set; } = null!;

    public string? Body { get; set; }

    /// <summary>Path inside the private chat-attachments bucket.</summary>
    public string? AttachmentPath { get; set; }
    public string? AttachmentContentType { get; set; }
}
