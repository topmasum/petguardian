using PetGuardian.Domain.Common;

namespace PetGuardian.Domain.Entities;

/// <summary>A chat thread between users, optionally about a specific booking.</summary>
public class Conversation : BaseEntity
{
    public Guid? BookingId { get; set; }
    public Booking? Booking { get; set; }

    /// <summary>Time of the newest message, used to sort the inbox.</summary>
    public DateTimeOffset? LastMessageAt { get; set; }

    public ICollection<ConversationParticipant> Participants { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
