namespace PetGuardian.Domain.Enums;

/// <summary>Caregiver verification. Only Approved caregivers appear in search.</summary>
public enum VerificationStatus
{
    NotSubmitted,
    Pending,
    Approved,
    Rejected
}
