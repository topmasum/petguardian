using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Reports;

public enum ReportTargetType
{
    Profile,
    Review,
    Booking,
    Message
}

public sealed record CreateReportRequest(ReportTargetType? TargetType, Guid TargetId, string? Reason, string? Description);

public sealed record ReportDto(
    Guid Id,
    Guid ReporterId,
    string ReporterName,
    ReportTargetType TargetType,
    Guid TargetId,
    string Reason,
    string? Description,
    ReportStatus Status,
    Guid? ResolvedById,
    DateTimeOffset? ResolvedAt,
    string? ResolutionNote,
    DateTimeOffset CreatedAt);
