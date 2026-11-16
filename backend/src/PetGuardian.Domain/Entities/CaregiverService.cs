using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>A service a caregiver offers, with its price. One row per service type per caregiver.</summary>
public class CaregiverService : BaseEntity
{
    public Guid CaregiverId { get; set; }
    public CaregiverProfile Caregiver { get; set; } = null!;

    public ServiceType ServiceType { get; set; }

    /// <summary>Price in BDT.</summary>
    public decimal Price { get; set; }
    public PriceUnit PriceUnit { get; set; }

    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
