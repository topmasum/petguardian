using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.Application.DTOs.Reviews;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

/// <summary>Endpoints for the public website. No login needed, so they return nothing private.</summary>
[ApiController]
[Route("api/v1/public")]
[AllowAnonymous]
public sealed class PublicController(IReviewService reviews) : ControllerBase
{
    /// <summary>Recent 4–5 star reviews (names shortened) and site-wide review totals, for the home page.</summary>
    [HttpGet("reviews")]
    [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any)]
    [ProducesResponseType<ReviewHighlightsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReviewHighlightsDto>> Reviews([FromQuery] ReviewHighlightsQuery query, CancellationToken ct) =>
        Ok(await reviews.GetHighlightsAsync(query, ct));
}
