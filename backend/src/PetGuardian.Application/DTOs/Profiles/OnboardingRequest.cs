using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Profiles;

/// <summary>Body of POST /api/v1/profiles/me/onboarding.</summary>
public sealed record OnboardingRequest(
    UserRole Role,
    string FullName,
    string? PhoneNumber,
    string? City,
    string? Area);
