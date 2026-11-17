using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>
/// One row per Supabase Auth user. Id is the same as auth.users.id.
/// Holds the application role, which is the source of truth for authorization.
/// </summary>
public class Profile : BaseEntity
{
    /// <summary>Null until the user finishes onboarding and chooses Owner or Caregiver.</summary>
    public UserRole? Role { get; set; }

    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    /// <summary>Path inside the Supabase Storage bucket, not a full URL.</summary>
    public string? AvatarPath { get; set; }

    public string? City { get; set; }
    public string? Area { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTimeOffset? SuspendedAt { get; set; }
    public string? SuspensionReason { get; set; }

    /// <summary>Average of reviews this user has RECEIVED (owners and caregivers both get rated).</summary>
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }

    // Navigation properties (relationships EF Core can follow)
    public ICollection<Pet> Pets { get; set; } = [];
    public CaregiverProfile? CaregiverProfile { get; set; }
}
