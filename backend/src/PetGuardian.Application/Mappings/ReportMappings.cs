using PetGuardian.Application.DTOs.Reports;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Application.Mappings;

public static class ReportMappings
{
    /// <summary>Runs in memory (after the query), so the target can be worked out with plain C#.</summary>
    public static ReportDto ToDto(this Report r, string reporterName)
    {
        var (type, id) = r switch
        {
            { ReportedProfileId: { } p } => (ReportTargetType.Profile, p),
            { ReportedReviewId: { } v } => (ReportTargetType.Review, v),
            { ReportedBookingId: { } b } => (ReportTargetType.Booking, b),
            { ReportedMessageId: { } m } => (ReportTargetType.Message, m),
            _ => (ReportTargetType.Profile, Guid.Empty)
        };

        return new ReportDto(
            r.Id, r.ReporterId, reporterName, type, id, r.Reason, r.Description,
            r.Status, r.ResolvedById, r.ResolvedAt, r.ResolutionNote, r.CreatedAt);
    }
}
