namespace PetGuardian.Application.DTOs.Profiles;

/// <summary>Body of PUT /api/v1/profiles/me. Email and role cannot be changed here.</summary>
public sealed record UpdateProfileRequest(
    string FullName,
    string? PhoneNumber,
    string? City,
    string? Area);
