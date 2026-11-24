using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.API.Configuration;
using PetGuardian.Application.DTOs.Media;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.API.Controllers;

/// <summary>
/// File uploads (multipart/form-data, field name "file"). The browser sends the file to
/// THIS API, never straight to Supabase, so every upload is checked and authorized here.
/// </summary>
[ApiController]
[Route("api/v1")]
public sealed class MediaController(IMediaService media) : ControllerBase
{
    private const long MaxRequestBytes = 11 * 1024 * 1024;   // a little above the 10 MB document limit

    // ---------- avatar (any onboarded user)
    [HttpPut("profiles/me/avatar")]
    [Authorize(Policy = Policies.Onboarded)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestBytes)]
    [ProducesResponseType<MediaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MediaDto>> SetAvatar(IFormFile file, CancellationToken ct) =>
        Ok(await media.SetMyAvatarAsync(ToUpload(file), ct));

    [HttpDelete("profiles/me/avatar")]
    [Authorize(Policy = Policies.Onboarded)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAvatar(CancellationToken ct)
    {
        await media.DeleteMyAvatarAsync(ct);
        return NoContent();
    }

    // ---------- pet photo (owner of the pet)
    [HttpPut("pets/{id:guid}/photo")]
    [Authorize(Policy = Policies.Owner)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestBytes)]
    [ProducesResponseType<MediaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MediaDto>> SetPetPhoto(Guid id, IFormFile file, CancellationToken ct) =>
        Ok(await media.SetPetPhotoAsync(id, ToUpload(file), ct));

    [HttpDelete("pets/{id:guid}/photo")]
    [Authorize(Policy = Policies.Owner)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeletePetPhoto(Guid id, CancellationToken ct)
    {
        await media.DeletePetPhotoAsync(id, ct);
        return NoContent();
    }

    // ---------- caregiver verification documents (private)
    [HttpPost("caregivers/me/documents")]
    [Authorize(Policy = Policies.Caregiver)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestBytes)]
    [ProducesResponseType<CaregiverDocumentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CaregiverDocumentDto>> UploadDocument(
        IFormFile file, [FromForm] DocumentType documentType, CancellationToken ct)
    {
        var document = await media.UploadMyDocumentAsync(documentType, ToUpload(file), ct);
        return StatusCode(StatusCodes.Status201Created, document);
    }

    [HttpGet("caregivers/me/documents")]
    [Authorize(Policy = Policies.Caregiver)]
    public async Task<ActionResult<IReadOnlyList<CaregiverDocumentDto>>> MyDocuments(CancellationToken ct) =>
        Ok(await media.ListMyDocumentsAsync(ct));

    [HttpDelete("caregivers/me/documents/{id:guid}")]
    [Authorize(Policy = Policies.Caregiver)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteDocument(Guid id, CancellationToken ct)
    {
        await media.DeleteMyDocumentAsync(id, ct);
        return NoContent();
    }

    [HttpGet("admin/caregivers/{id:guid}/documents")]
    [Authorize(Policy = Policies.Admin)]
    public async Task<ActionResult<IReadOnlyList<CaregiverDocumentDto>>> CaregiverDocuments(Guid id, CancellationToken ct) =>
        Ok(await media.ListDocumentsForCaregiverAsync(id, ct));

    /// <summary>A 10-minute link to view a document. Its caregiver or an admin only, otherwise 404.</summary>
    [HttpGet("documents/{id:guid}/url")]
    [Authorize(Policy = Policies.Onboarded)]
    public async Task<ActionResult<SignedUrlDto>> DocumentUrl(Guid id, CancellationToken ct) =>
        Ok(await media.GetDocumentUrlAsync(id, ct));

    private static FileUpload ToUpload(IFormFile file) => new(file.OpenReadStream(), file.FileName, file.Length);
}
