using PetGuardian.Application.DTOs.Profiles;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Application.Mappings;

/// <summary>Hand-written mapping: explicit, fast, and easy to debug.</summary>
public static class ProfileMappings
{
    public static ProfileDto ToDto(this Profile p) => new(
        p.Id, p.Email, p.FullName, p.Role, p.Role != null,
        p.PhoneNumber, p.City, p.Area, p.IsActive,
        p.AverageRating, p.ReviewCount, p.CreatedAt, p.AvatarPath);
}
