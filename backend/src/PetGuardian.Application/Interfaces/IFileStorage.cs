namespace PetGuardian.Application.Interfaces;

/// <summary>Bucket names in Supabase Storage.</summary>
public static class StorageBuckets
{
    /// <summary>Public bucket: avatars and pet photos (anyone with the URL can view).</summary>
    public const string PublicMedia = "public-media";

    /// <summary>PRIVATE bucket: caregiver verification documents (signed URLs only).</summary>
    public const string CaregiverDocuments = "caregiver-documents";
}

/// <summary>File storage. Implemented with Supabase Storage in Infrastructure.</summary>
public interface IFileStorage
{
    Task UploadAsync(string bucket, string path, byte[] content, string contentType, CancellationToken ct);
    Task DeleteAsync(string bucket, string path, CancellationToken ct);

    /// <summary>A temporary link to a file in a private bucket.</summary>
    Task<string> CreateSignedUrlAsync(string bucket, string path, TimeSpan expiresIn, CancellationToken ct);

    /// <summary>The permanent link to a file in a public bucket.</summary>
    string GetPublicUrl(string bucket, string path);
}
