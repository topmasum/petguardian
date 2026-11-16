using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>A verification document uploaded by a caregiver, reviewed by an admin.</summary>
public class CaregiverDocument : BaseEntity
{
    public Guid CaregiverId { get; set; }
    public CaregiverProfile Caregiver { get; set; } = null!;

    public DocumentType DocumentType { get; set; }

    /// <summary>Path inside the PRIVATE Storage bucket. Served only via short-lived signed URLs.</summary>
    public string FilePath { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }

    public VerificationStatus Status { get; set; } = VerificationStatus.Pending;
    public Guid? ReviewedById { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
}
