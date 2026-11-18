using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Pets;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Controllers;

[ApiController]
[Route("api/v1/pets")]
[Authorize(Policy = Policies.Owner)]
public sealed class PetsController(IPetService petService) : ControllerBase
{
    /// <summary>All pets of the logged-in owner.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PetDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PetDto>>> GetMine(CancellationToken ct) =>
        Ok(await petService.GetMyPetsAsync(ct));

    /// <summary>One of my pets. 404 if it doesn't exist OR belongs to someone else.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<PetDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await petService.GetMyPetAsync(id, ct));

    [HttpPost]
    [ProducesResponseType<PetDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PetDto>> Create(PetRequest request, CancellationToken ct)
    {
        var pet = await petService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = pet.Id }, pet);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<PetDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PetDto>> Update(Guid id, PetRequest request, CancellationToken ct) =>
        Ok(await petService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await petService.DeleteAsync(id, ct);
        return NoContent();
    }
}
