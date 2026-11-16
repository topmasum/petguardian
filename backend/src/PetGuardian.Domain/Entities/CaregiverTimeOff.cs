using PetGuardian.Domain.Common;

namespace PetGuardian.Domain.Entities;

/// <summary>A one-off period when the caregiver is NOT available (holiday, sick day...).</summary>
public class CaregiverTimeOff : BaseEntity
{
    public Guid CaregiverId { get; set; }
    public CaregiverProfile Caregiver { get; set; } = null!;

    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public string? Reason { get; set; }
}
