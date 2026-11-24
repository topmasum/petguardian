using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.Infrastructure.Storage;

/// <summary>
/// Talks to the Supabase Storage REST API with the project's SECRET key.
/// New-style secret keys (sb_secret_...) are not JWTs: they go in the "apikey" header only,
/// never in "Authorization: Bearer". The key is read from configuration (user-secrets in
/// development, an environment variable in production) and never leaves the server.
/// </summary>
public sealed class SupabaseFileStorage(HttpClient http, IConfiguration configuration) : IFileStorage
{
    private string StorageUrl =>
        (configuration["Supabase:Url"] ?? throw new InvalidOperationException("Supabase:Url is not configured."))
        .TrimEnd('/') + "/storage/v1";

    private string SecretKey =>
        configuration["Supabase:SecretKey"]
        ?? throw new InvalidOperationException(
            "Supabase:SecretKey is not configured. Set it with dotnet user-secrets (development) " +
            "or the Supabase__SecretKey environment variable (production).");

    public async Task UploadAsync(string bucket, string path, byte[] content, string contentType, CancellationToken ct)
    {
        using var request = Create(HttpMethod.Post, $"{StorageUrl}/object/{bucket}/{Escape(path)}");
        request.Content = new ByteArrayContent(content);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        request.Headers.Add("x-upsert", "false");
        request.Headers.Add("cache-control", "max-age=3600");

        using var response = await http.SendAsync(request, ct);
        await EnsureSuccessAsync(response, "upload", ct);
    }

    public async Task DeleteAsync(string bucket, string path, CancellationToken ct)
    {
        using var request = Create(HttpMethod.Delete, $"{StorageUrl}/object/{bucket}/{Escape(path)}");
        using var response = await http.SendAsync(request, ct);
        await EnsureSuccessAsync(response, "delete", ct);
    }

    public async Task<string> CreateSignedUrlAsync(string bucket, string path, TimeSpan expiresIn, CancellationToken ct)
    {
        using var request = Create(HttpMethod.Post, $"{StorageUrl}/object/sign/{bucket}/{Escape(path)}");
        request.Content = JsonContent.Create(new { expiresIn = (int)expiresIn.TotalSeconds });

        using var response = await http.SendAsync(request, ct);
        await EnsureSuccessAsync(response, "sign", ct);

        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var relative = json.RootElement.TryGetProperty("signedURL", out var a) ? a.GetString()
                     : json.RootElement.TryGetProperty("signedUrl", out var b) ? b.GetString()
                     : null;
        if (string.IsNullOrEmpty(relative))
            throw new InvalidOperationException("Supabase Storage did not return a signed URL.");

        // The API returns a path like "/object/sign/bucket/file?token=...".
        return relative.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? relative : StorageUrl + relative;
    }

    public string GetPublicUrl(string bucket, string path) => $"{StorageUrl}/object/public/{bucket}/{Escape(path)}";

    private HttpRequestMessage Create(HttpMethod method, string url)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Add("apikey", SecretKey);
        return request;
    }

    private static string Escape(string path) => string.Join('/', path.Split('/').Select(Uri.EscapeDataString));

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, string operation, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync(ct);
        throw new InvalidOperationException(
            $"Supabase Storage {operation} failed with {(int)response.StatusCode}: {body}");
    }
}
