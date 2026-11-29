using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace PetGuardian.IntegrationTests.Infrastructure;

/// <summary>
/// Creates JWTs like Supabase does, but signed with a key generated for the tests.
/// The test API is configured to trust ONLY this key.
/// </summary>
/// <remarks>
/// We keep only the key's raw numbers (ECParameters) and build a NEW ECDsa object every time
/// one is needed. Sharing one static ECDsa object across all test classes broke on Windows:
/// once it was disposed (e.g. when a test host shut down), every later test failed with
/// "CryptographicException: The supplied handle is invalid".
/// Signature-provider caching is also turned off, so no cached provider can hold a dead key.
/// </remarks>
public static class TestTokens
{
    private const string KeyId = "test-key";

    /// <summary>The trusted test key's numbers, generated once per test run.</summary>
    private static readonly ECParameters TrustedKeyParameters = NewKeyParameters();

    /// <summary>A fresh key object for the trusted test key (same numbers every time).</summary>
    public static ECDsaSecurityKey SigningKey => FromParameters(TrustedKeyParameters);

    /// <summary>A different, untrusted key (for "signed with another key" tests).</summary>
    public static ECDsaSecurityKey CreateKey() => FromParameters(NewKeyParameters());

    public static string Create(
        Guid userId,
        string issuer,
        string audience = "authenticated",
        DateTime? expires = null,
        SecurityKey? signingKey = null)
    {
        var expiresAt = expires ?? DateTime.UtcNow.AddMinutes(10);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            IssuedAt = expiresAt.AddMinutes(-15),
            NotBefore = expiresAt.AddMinutes(-15),
            Expires = expiresAt,
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", userId.ToString()),
                new Claim("role", "authenticated")   // like Supabase; our API must ignore it
            ]),
            SigningCredentials = new SigningCredentials(signingKey ?? SigningKey, SecurityAlgorithms.EcdsaSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private static ECParameters NewKeyParameters()
    {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        return ecdsa.ExportParameters(includePrivateParameters: true);
    }

    private static ECDsaSecurityKey FromParameters(ECParameters parameters) =>
        new(ECDsa.Create(parameters))
        {
            KeyId = KeyId,
            CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false }
        };
}