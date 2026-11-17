using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>An in-app notification for one user.</summary>
public class Notification : BaseEntity
{
    public Guid RecipientId { get; set; }
    public Profile Recipient { get; set; } = null!;

    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;

    // Optional links so the frontend can open the right page
    public Guid? BookingId { get; set; }
    public Guid? ConversationId { get; set; }

    /// <summary>Null = unread.</summary>
    public DateTimeOffset? ReadAt { get; set; }
}
