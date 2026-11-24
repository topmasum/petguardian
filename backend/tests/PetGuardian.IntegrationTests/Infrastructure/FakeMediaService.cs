using PetGuardian.Application.DTOs.Media;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.IntegrationTests.Infrastructure;

public sealed class FakeMediaService : IMediaService
{
    private static readonly MediaDto Media = new("avatars/x/y.jpg", "https://example.test/y.jpg");
    private static CaregiverDocumentDto Doc() =>
        new(Guid.NewGuid(), DocumentType.NationalId, "id.pdf", "application/pdf", 100, VerificationStatus.Pending, null, DateTimeOffset.UtcNow);

    public Task<MediaDto> SetMyAvatarAsync(FileUpload file, CancellationToken ct) => Task.FromResult(Media);
    public Task DeleteMyAvatarAsync(CancellationToken ct) => Task.CompletedTask;
    public Task<MediaDto> SetPetPhotoAsync(Guid petId, FileUpload file, CancellationToken ct) => Task.FromResult(Media);
    public Task DeletePetPhotoAsync(Guid petId, CancellationToken ct) => Task.CompletedTask;
    public Task<CaregiverDocumentDto> UploadMyDocumentAsync(DocumentType type, FileUpload file, CancellationToken ct) => Task.FromResult(Doc());
    public Task<IReadOnlyList<CaregiverDocumentDto>> ListMyDocumentsAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<CaregiverDocumentDto>>([]);
    public Task DeleteMyDocumentAsync(Guid documentId, CancellationToken ct) => Task.CompletedTask;
    public Task<IReadOnlyList<CaregiverDocumentDto>> ListDocumentsForCaregiverAsync(Guid caregiverId, CancellationToken ct) => Task.FromResult<IReadOnlyList<CaregiverDocumentDto>>([]);
    public Task<SignedUrlDto> GetDocumentUrlAsync(Guid documentId, CancellationToken ct) =>
        Task.FromResult(new SignedUrlDto("https://example.test/signed", DateTimeOffset.UtcNow.AddMinutes(10)));
}
