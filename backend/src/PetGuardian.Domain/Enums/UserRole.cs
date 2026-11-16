namespace PetGuardian.Domain.Enums;

/// <summary>Application role. Stored in our database, never trusted from the client.</summary>
public enum UserRole
{
    Owner,
    Caregiver,
    Admin
}
