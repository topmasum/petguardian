using PetGuardian.Application.DTOs.Reports;

namespace PetGuardian.Application.Interfaces;

/// <summary>Users reporting a profile, review, booking or message to the admins.</summary>
public interface IReportService
{
    Task<ReportDto> CreateAsync(CreateReportRequest request, CancellationToken ct);
}
