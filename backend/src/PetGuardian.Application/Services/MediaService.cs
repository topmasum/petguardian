using System.Linq.Expressions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Media;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;
using PetGuardian.Domain.Media;

namespace PetGuardian.Application.Services;

/// <summary>
/// Uploads go: check the bytes -> upload to Storage -> save the path in the database.
/// If the database save fails, the uploaded file is removed again. Old files are removed
/// after the new path is saved. Every upload gets a new random name, so browsers never
/// show a stale cached image.
/// </summary>
public sealed class MediaService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IFileStorage storage,
    ILogger<MediaService> logger) : IMediaService
{
    private const int MaxDocumentsPerCaregiver = 10;
    private static readonly TimeSpan SignedUrlLifetime = TimeSpan.FromMinutes(10);

    private static readonly Expression<Func<CaregiverDocument, CaregiverDocumentDto>> ToDocumentDto = d =>
        new CaregiverDocumentDto(d.Id, d.DocumentType, d.OriginalFileName, d.ContentType, d.FileSizeBytes,
            d.Status, d.RejectionReason, d.CreatedAt);

    // ================================================================ avatar
    public async Task<MediaDto> SetMyAvatarAsync(FileUpload file, CancellationToken ct)
    {
        var (bytes, type) = await ReadAndCheckAsync(file, FileRules.ImageTypes, FileRules.MaxImageBytes, ct);
        var me = currentUser.UserId;
        var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Id == me, ct)
            ?? throw new NotFoundException("Profile not found.");

        var path = $"avatars/{me}/{Guid.NewGuid():N}{FileRules.Extension(type)}";
        var old = profile.AvatarPath;

        await storage.UploadAsync(StorageBuckets.PublicMedia, path, bytes, type, ct);
        profile.AvatarPath = path;
        await SaveOrRemoveUploadAsync(StorageBuckets.PublicMedia, path, ct);
        await TryDeleteAsync(StorageBuckets.PublicMedia, old);

        return new MediaDto(path, storage.GetPublicUrl(StorageBuckets.PublicMedia, path));
    }

    public async Task DeleteMyAvatarAsync(CancellationToken ct)
    {
        var me = currentUser.UserId;
        var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Id == me, ct)
            ?? throw new NotFoundException("Profile not found.");
        if (profile.AvatarPath is not { } old) return;

        profile.AvatarPath = null;
        await db.SaveChangesAsync(ct);
        await TryDeleteAsync(StorageBuckets.PublicMedia, old);
    }

    // ================================================================ pet photo
    public async Task<MediaDto> SetPetPhotoAsync(Guid petId, FileUpload file, CancellationToken ct)
    {
        var (bytes, type) = await ReadAndCheckAsync(file, FileRules.ImageTypes, FileRules.MaxImageBytes, ct);
        var pet = await MyPetAsync(petId, ct);

        var path = $"pets/{pet.OwnerId}/{pet.Id}/{Guid.NewGuid():N}{FileRules.Extension(type)}";
        var old = pet.PhotoPath;

        await storage.UploadAsync(StorageBuckets.PublicMedia, path, bytes, type, ct);
        pet.PhotoPath = path;
        await SaveOrRemoveUploadAsync(StorageBuckets.PublicMedia, path, ct);
        await TryDeleteAsync(StorageBuckets.PublicMedia, old);

        return new MediaDto(path, storage.GetPublicUrl(StorageBuckets.PublicMedia, path));
    }

    public async Task DeletePetPhotoAsync(Guid petId, CancellationToken ct)
    {
        var pet = await MyPetAsync(petId, ct);
        if (pet.PhotoPath is not { } old) return;

        pet.PhotoPath = null;
        await db.SaveChangesAsync(ct);
        await TryDeleteAsync(StorageBuckets.PublicMedia, old);
    }

    // ================================================================ caregiver documents (private)
    public async Task<CaregiverDocumentDto> UploadMyDocumentAsync(DocumentType type, FileUpload file, CancellationToken ct)
    {
        if (!Enum.IsDefined(type))
            throw new ValidationException([new ValidationFailure("documentType", "Invalid document type.")]);

        var (bytes, contentType) = await ReadAndCheckAsync(file, FileRules.DocumentTypes, FileRules.MaxDocumentBytes, ct);
        var me = currentUser.UserId;

        if (!await db.CaregiverProfiles.AnyAsync(c => c.Id == me, ct))
            throw new NotFoundException("Caregiver profile not found.");

        var count = await db.CaregiverDocuments.CountAsync(d => d.CaregiverId == me && d.Status != VerificationStatus.Rejected, ct);
        if (count >= MaxDocumentsPerCaregiver)
            throw new BusinessRuleException($"You can keep at most {MaxDocumentsPerCaregiver} documents. Delete one first.");

        var path = $"{me}/{Guid.NewGuid():N}{FileRules.Extension(contentType)}";
        await storage.UploadAsync(StorageBuckets.CaregiverDocuments, path, bytes, contentType, ct);

        var document = new CaregiverDocument
        {
            CaregiverId = me,
            DocumentType = type,
            FilePath = path,
            OriginalFileName = SafeFileName(file.FileName),
            ContentType = contentType,
            FileSizeBytes = bytes.Length,
            Status = VerificationStatus.Pending
        };
        db.CaregiverDocuments.Add(document);
        await SaveOrRemoveUploadAsync(StorageBuckets.CaregiverDocuments, path, ct);

        return await db.CaregiverDocuments.AsNoTracking().Where(d => d.Id == document.Id).Select(ToDocumentDto).FirstAsync(ct);
    }

    public async Task<IReadOnlyList<CaregiverDocumentDto>> ListMyDocumentsAsync(CancellationToken ct) =>
        await ListDocumentsForCaregiverAsync(currentUser.UserId, ct);

    public async Task<IReadOnlyList<CaregiverDocumentDto>> ListDocumentsForCaregiverAsync(Guid caregiverId, CancellationToken ct) =>
        await db.CaregiverDocuments.AsNoTracking()
            .Where(d => d.CaregiverId == caregiverId)
            .OrderByDescending(d => d.CreatedAt)
            .Select(ToDocumentDto)
            .ToListAsync(ct);

    public async Task DeleteMyDocumentAsync(Guid documentId, CancellationToken ct)
    {
        var me = currentUser.UserId;
        var document = await db.CaregiverDocuments.FirstOrDefaultAsync(d => d.Id == documentId && d.CaregiverId == me, ct)
            ?? throw new NotFoundException("Document not found.");
        if (document.Status == VerificationStatus.Approved)
            throw new ConflictException("Approved documents cannot be deleted.");

        db.CaregiverDocuments.Remove(document);
        await db.SaveChangesAsync(ct);
        await TryDeleteAsync(StorageBuckets.CaregiverDocuments, document.FilePath);
    }

    public async Task<SignedUrlDto> GetDocumentUrlAsync(Guid documentId, CancellationToken ct)
    {
        var me = currentUser.UserId;
        var isAdmin = currentUser.Role == UserRole.Admin;

        var path = await db.CaregiverDocuments.AsNoTracking()
            .Where(d => d.Id == documentId && (isAdmin || d.CaregiverId == me))
            .Select(d => d.FilePath)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Document not found.");

        var url = await storage.CreateSignedUrlAsync(StorageBuckets.CaregiverDocuments, path, SignedUrlLifetime, ct);
        return new SignedUrlDto(url, DateTimeOffset.UtcNow.Add(SignedUrlLifetime));
    }

    // ================================================================ helpers
    private async Task<Pet> MyPetAsync(Guid petId, CancellationToken ct)
    {
        var me = currentUser.UserId;
        return await db.Pets.FirstOrDefaultAsync(p => p.Id == petId && p.OwnerId == me && p.DeletedAt == null, ct)
            ?? throw new NotFoundException("Pet not found.");
    }

    /// <summary>Reads the upload (enforcing the size limit while reading) and detects its real type.</summary>
    private static async Task<(byte[] Bytes, string ContentType)> ReadAndCheckAsync(
        FileUpload file, string[] allowedTypes, long maxBytes, CancellationToken ct)
    {
        if (file.Length <= 0)
            throw Invalid("The file is empty.");
        if (file.Length > maxBytes)
            throw Invalid($"The file is too large. Maximum is {maxBytes / (1024 * 1024)} MB.");

        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await file.Content.ReadAsync(chunk, ct)) > 0)
        {
            if (buffer.Length + read > maxBytes)
                throw Invalid($"The file is too large. Maximum is {maxBytes / (1024 * 1024)} MB.");
            buffer.Write(chunk, 0, read);
        }

        var bytes = buffer.ToArray();
        if (bytes.Length == 0)
            throw Invalid("The file is empty.");

        var type = FileRules.DetectContentType(bytes.AsSpan(0, Math.Min(bytes.Length, 16)));
        if (type is null || !allowedTypes.Contains(type))
            throw Invalid($"Unsupported file type. Allowed: {string.Join(", ", allowedTypes)}.");

        return (bytes, type);
    }

    private static ValidationException Invalid(string message) =>
        new ValidationException([new ValidationFailure("file", message)]);

    private async Task SaveOrRemoveUploadAsync(string bucket, string path, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            await TryDeleteAsync(bucket, path);   // don't leave an orphan file behind
            throw;
        }
    }

    /// <summary>Best effort: a leftover file is harmless, so a failed delete is only logged.</summary>
    private async Task TryDeleteAsync(string bucket, string? path)
    {
        if (string.IsNullOrEmpty(path)) return;
        try
        {
            await storage.DeleteAsync(bucket, path, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not delete {Bucket}/{Path} from storage.", bucket, path);
        }
    }

    private static string SafeFileName(string fileName)
    {
        var name = Path.GetFileName(fileName ?? "").Trim();
        if (name.Length == 0) name = "document";
        return name.Length > 255 ? name[^255..] : name;
    }
}
