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
}
