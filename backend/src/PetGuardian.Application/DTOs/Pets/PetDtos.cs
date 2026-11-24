using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Pets;

public sealed record PetDto(
    Guid Id,
    string Name,
    PetSpecies Species,
    string? Breed,
    PetSex Sex,
    DateOnly? DateOfBirth,
    decimal? WeightKg,
    bool IsVaccinated,
    string? MedicalNotes,
    string? BehaviorNotes,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    string? PhotoPath);

/// <summary>Body for POST and PUT. PUT is a full replacement: send every field.</summary>
public sealed record PetRequest(
    string Name,
    PetSpecies? Species,
    string? Breed,
    PetSex Sex,
    DateOnly? DateOfBirth,
    decimal? WeightKg,
    bool IsVaccinated,
    string? MedicalNotes,
    string? BehaviorNotes);
