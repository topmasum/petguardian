namespace PetGuardian.Domain.Media;

/// <summary>
/// What files we accept. The type is detected from the file's first bytes ("magic numbers"),
/// NOT from the name or the Content-Type the client sends, which are easy to fake.
/// </summary>
public static class FileRules
{
    public const long MaxImageBytes = 5 * 1024 * 1024;      // 5 MB
    public const long MaxDocumentBytes = 10 * 1024 * 1024;  // 10 MB

    public static readonly string[] ImageTypes = ["image/jpeg", "image/png", "image/webp"];
    public static readonly string[] DocumentTypes = ["image/jpeg", "image/png", "application/pdf"];

    private static ReadOnlySpan<byte> Png => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static ReadOnlySpan<byte> Riff => "RIFF"u8;
    private static ReadOnlySpan<byte> Webp => "WEBP"u8;
    private static ReadOnlySpan<byte> Pdf => "%PDF-"u8;

    /// <summary>Returns the real content type, or null if it is not a type we know.</summary>
    public static string? DetectContentType(ReadOnlySpan<byte> header)
    {
        if (header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) return "image/jpeg";
        if (header.Length >= 8 && header[..8].SequenceEqual(Png)) return "image/png";
        if (header.Length >= 12 && header[..4].SequenceEqual(Riff) && header.Slice(8, 4).SequenceEqual(Webp)) return "image/webp";
        if (header.Length >= 5 && header[..5].SequenceEqual(Pdf)) return "application/pdf";
        return null;
    }

    public static string Extension(string contentType) => contentType switch
    {
        "image/jpeg" => ".jpg",
        "image/png" => ".png",
        "image/webp" => ".webp",
        "application/pdf" => ".pdf",
        _ => throw new ArgumentOutOfRangeException(nameof(contentType))
    };
}
