using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>A pet belonging to an owner. Soft-deleted so past bookings keep their history.</summary>
public class Pet : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Profile Owner { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public PetSpecies Species { get; set; }
    public string? Breed { get; set; }
    public PetSex Sex { get; set; } = PetSex.Unknown;
    public DateOnly? DateOfBirth { get; set; }
    public decimal? WeightKg { get; set; }

    public string? PhotoPath { get; set; }

    public bool IsVaccinated { get; set; }
    public string? MedicalNotes { get; set; }
    public string? BehaviorNotes { get; set; }

    /// <summary>Set when the owner deletes the pet. Null means active.</summary>
    public DateTimeOffset? DeletedAt { get; set; }
}
