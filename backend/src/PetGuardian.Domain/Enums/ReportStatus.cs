namespace PetGuardian.Domain.Enums;

/// <summary>Status of a user report reviewed by admins.</summary>
public enum ReportStatus
{
    Open,
    UnderReview,
    Resolved,
    Dismissed
}
