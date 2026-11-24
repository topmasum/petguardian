using PetGuardian.Application.DTOs.Media;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Interfaces;

public interface IMediaService
{
    Task<MediaDto> SetMyAvatarAsync(FileUpload file, CancellationToken ct);
    Task DeleteMyAvatarAsync(CancellationToken ct);

    Task<MediaDto> SetPetPhotoAsync(Guid petId, FileUpload file, CancellationToken ct);
    Task DeletePetPhotoAsync(Guid petId, CancellationToken ct);

    Task<CaregiverDocumentDto> UploadMyDocumentAsync(DocumentType type, FileUpload file, CancellationToken ct);
    Task<IReadOnlyList<CaregiverDocumentDto>> ListMyDocumentsAsync(CancellationToken ct);
    Task DeleteMyDocumentAsync(Guid documentId, CancellationToken ct);

    /// <summary>Admin view of a caregiver's documents.</summary>
    Task<IReadOnlyList<CaregiverDocumentDto>> ListDocumentsForCaregiverAsync(Guid caregiverId, CancellationToken ct);

    /// <summary>10-minute link to a document. Only its caregiver or an admin.</summary>
    Task<SignedUrlDto> GetDocumentUrlAsync(Guid documentId, CancellationToken ct);
}
