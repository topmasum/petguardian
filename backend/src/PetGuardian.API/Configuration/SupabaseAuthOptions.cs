namespace PetGuardian.API.Configuration;

/// <summary>Public Supabase settings (no secrets) from the "Supabase" config section.</summary>
public sealed class SupabaseAuthOptions
{
    public const string SectionName = "Supabase";

    /// <summary>e.g. https://your-project-ref.supabase.co</summary>
    public string Url { get; init; } = string.Empty;

    public string JwtAudience { get; init; } = "authenticated";

    public string Issuer => $"{Url.TrimEnd('/')}/auth/v1";

    public string JwksUrl => $"{Issuer}/.well-known/jwks.json";
}
