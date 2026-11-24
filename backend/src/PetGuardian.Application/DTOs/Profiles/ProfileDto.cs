using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Profiles;

/// <summary>The logged-in user's own profile, as returned by GET /api/v1/profiles/me.</summary>
public sealed record ProfileDto(
    Guid Id,
    string Email,
    string FullName,
    UserRole? Role,
    bool IsOnboarded,
    string? PhoneNumber,
    string? City,
    string? Area,
    bool IsActive,
    decimal AverageRating,
    int ReviewCount,
    DateTimeOffset CreatedAt,
    string? AvatarPath);
