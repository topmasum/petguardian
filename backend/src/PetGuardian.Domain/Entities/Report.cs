using PetGuardian.Domain.Common;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Entities;

/// <summary>
/// A user report about exactly ONE target: a profile, review, booking or message.
/// </summary>
public class Report : BaseEntity
{
    public Guid ReporterId { get; set; }
    public Profile Reporter { get; set; } = null!;

    // Exactly one of these must be set (enforced by a check constraint)
    public Guid? ReportedProfileId { get; set; }
    public Guid? ReportedReviewId { get; set; }
    public Guid? ReportedBookingId { get; set; }
    public Guid? ReportedMessageId { get; set; }

    /// <summary>Short category, e.g. "Harassment", "Fake profile", "No-show".</summary>
    public string Reason { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ReportStatus Status { get; set; } = ReportStatus.Open;
    public Guid? ResolvedById { get; set; }
    public DateTimeOffset? ResolvedAt { get; set; }
    public string? ResolutionNote { get; set; }
}
