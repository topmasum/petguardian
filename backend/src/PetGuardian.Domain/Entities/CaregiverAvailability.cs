using PetGuardian.Domain.Common;

namespace PetGuardian.Domain.Entities;

/// <summary>
/// A weekly recurring time slot, e.g. "Monday 09:00-17:00".
/// Times are in the caregiver's own time zone (CaregiverProfile.TimeZone).
/// </summary>
public class CaregiverAvailability : BaseEntity
{
    public Guid CaregiverId { get; set; }
    public CaregiverProfile Caregiver { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
