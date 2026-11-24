using System.Linq.Expressions;
using PetGuardian.Application.DTOs.Pets;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Application.Mappings;

public static class PetMappings
{
    /// <summary>Used inside LINQ queries: EF turns it into a SELECT of just these columns.</summary>
    public static readonly Expression<Func<Pet, PetDto>> Projection = p => new PetDto(
        p.Id, p.Name, p.Species, p.Breed, p.Sex, p.DateOfBirth, p.WeightKg,
        p.IsVaccinated, p.MedicalNotes, p.BehaviorNotes, p.CreatedAt, p.UpdatedAt, p.PhotoPath);

    private static readonly Func<Pet, PetDto> Compiled = Projection.Compile();

    /// <summary>Same mapping for an entity already in memory.</summary>
    public static PetDto ToDto(this Pet pet) => Compiled(pet);
}
