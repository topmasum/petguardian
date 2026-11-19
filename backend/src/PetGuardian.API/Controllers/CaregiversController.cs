using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Caregivers;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

[ApiController]
[Route("api/v1/caregivers")]
public sealed class CaregiversController(ICaregiverProfileService service) : ControllerBase
{
    // ---------- Public (any onboarded user) ----------

    /// <summary>Search approved caregivers.</summary>
    [HttpGet]
    [Authorize(Policy = Policies.Onboarded)]
    [ProducesResponseType<PagedResult<CaregiverSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<CaregiverSummaryDto>>> Search(
        [FromQuery] CaregiverSearchQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, ct));

    /// <summary>Public profile of an approved caregiver.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Policies.Onboarded)]
    [ProducesResponseType<CaregiverDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CaregiverDetailDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await service.GetPublicAsync(id, ct));

    // ---------- The caregiver's own profile ----------

    [HttpGet("me")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<CaregiverDetailDto>> GetMine(CancellationToken ct) =>
        Ok(await service.GetMineAsync(ct));

    [HttpPut("me")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<CaregiverDetailDto>> UpdateMine(UpdateCaregiverProfileRequest request, CancellationToken ct) =>
        Ok(await service.UpdateMineAsync(request, ct));

    [HttpPut("me/services")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<CaregiverDetailDto>> SetServices(SetServicesRequest request, CancellationToken ct) =>
        Ok(await service.SetServicesAsync(request, ct));

    [HttpPut("me/availability")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<CaregiverDetailDto>> SetAvailability(SetAvailabilityRequest request, CancellationToken ct) =>
        Ok(await service.SetAvailabilityAsync(request, ct));

    [HttpPost("me/submit-verification")]
    [Authorize(Policy = Policies.Caregiver)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CaregiverDetailDto>> SubmitForVerification(CancellationToken ct) =>
        Ok(await service.SubmitForVerificationAsync(ct));
}
