using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Reports;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

[ApiController]
[Route("api/v1/reports")]
[Authorize(Policy = Policies.Onboarded)]
public sealed class ReportsController(IReportService reports) : ControllerBase
{
    /// <summary>Report a profile, review, booking or message to the admins.</summary>
    [HttpPost]
    [ProducesResponseType<ReportDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReportDto>> Create(CreateReportRequest request, CancellationToken ct)
    {
        var report = await reports.CreateAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, report);
    }
}
