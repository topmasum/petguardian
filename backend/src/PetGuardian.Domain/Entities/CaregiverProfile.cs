using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>
/// Extra details for caregivers. Id is the same as the Profile Id (shared primary key 1:1).
/// </summary>
public class CaregiverProfile : BaseEntity
{
    public Profile Profile { get; set; } = null!;

    public string Bio { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }

    // Location used for search
    public string City { get; set; } = string.Empty;
    public string? Area { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    /// <summary>IANA time zone used to interpret weekly availability, e.g. "Asia/Dhaka".</summary>
    public string TimeZone { get; set; } = "Asia/Dhaka";

    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.NotSubmitted;
    public DateTimeOffset? VerifiedAt { get; set; }

    public ICollection<CaregiverService> Services { get; set; } = [];
    public ICollection<CaregiverAvailability> Availability { get; set; } = [];
    public ICollection<CaregiverTimeOff> TimeOff { get; set; } = [];
}
