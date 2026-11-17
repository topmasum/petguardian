using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>Append-only audit log of everything an admin does. Never updated or deleted.</summary>
public class AdminAction : BaseEntity
{
    public Guid AdminId { get; set; }
    public Profile Admin { get; set; } = null!;

    public AdminActionType ActionType { get; set; }

    /// <summary>What was acted on, e.g. "Profile", "Review", "Booking".</summary>
    public string TargetType { get; set; } = string.Empty;
    public Guid TargetId { get; set; }

    /// <summary>Optional extra information, e.g. the reason given.</summary>
    public string? Details { get; set; }
}
