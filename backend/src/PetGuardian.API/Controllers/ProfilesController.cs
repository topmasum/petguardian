using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Profiles;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

[ApiController]
[Route("api/v1/profiles")]
[Authorize(Policy = Policies.ActiveUser)]
public sealed class ProfilesController(IProfileService profileService) : ControllerBase
{
    /// <summary>Returns the profile of the logged-in user.</summary>
    [HttpGet("me")]
    [ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ProfileDto>> GetMe(CancellationToken cancellationToken)
    {
        return Ok(await profileService.GetMyProfileAsync(cancellationToken));
    }

    /// <summary>Choose Owner or Caregiver and fill in contact details. Allowed once.</summary>
    [HttpPost("me/onboarding")]
    [ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProfileDto>> CompleteOnboarding(
        OnboardingRequest request, CancellationToken cancellationToken)
    {
        return Ok(await profileService.CompleteOnboardingAsync(request, cancellationToken));
    }

    /// <summary>Update name, phone, city and area of the logged-in user.</summary>
    [HttpPut("me")]
    [ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProfileDto>> UpdateMe(
        UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        return Ok(await profileService.UpdateMyProfileAsync(request, cancellationToken));
    }
}
