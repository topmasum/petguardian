using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Media;

/// <summary>An uploaded file, independent of ASP.NET Core (the controller converts IFormFile to this).</summary>
public sealed record FileUpload(Stream Content, string FileName, long Length);

public sealed record MediaDto(string Path, string Url);

public sealed record SignedUrlDto(string Url, DateTimeOffset ExpiresAt);

public sealed record CaregiverDocumentDto(
    Guid Id,
    DocumentType DocumentType,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    VerificationStatus Status,
    string? RejectionReason,
    DateTimeOffset CreatedAt);
