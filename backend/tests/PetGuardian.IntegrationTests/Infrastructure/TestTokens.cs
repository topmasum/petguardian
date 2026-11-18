using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace PetGuardian.IntegrationTests.Infrastructure;

/// <summary>
/// Creates JWTs like Supabase does, but signed with a key generated for the tests.
/// The test API is configured to trust ONLY this key.
/// </summary>
public static class TestTokens
{
    public static readonly ECDsaSecurityKey SigningKey = CreateKey();

    public static ECDsaSecurityKey CreateKey() =>
        new(ECDsa.Create(ECCurve.NamedCurves.nistP256)) { KeyId = "test-key" };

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
}
