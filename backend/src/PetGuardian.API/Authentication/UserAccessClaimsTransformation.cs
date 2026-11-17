using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.API.Authentication;

/// <summary>
/// Runs after the JWT is verified: looks up the user's role and active flag in
/// OUR database and attaches them as claims. The token's own "role" claim is ignored.
/// </summary>
public sealed class UserAccessClaimsTransformation(IUserAccessProvider accessProvider) : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            return principal;
        }

        // ASP.NET Core may call this more than once per request; only add claims once.
        if (principal.Identities.Any(i => i.AuthenticationType == AccessClaims.AuthenticationType))
        {
            return principal;
        }

        if (!Guid.TryParse(principal.FindFirst("sub")?.Value, out var userId))
        {
            return principal;
        }

        var access = await accessProvider.GetAsync(userId);

        var claims = new List<Claim>
        {
            new(AccessClaims.Active, access is { IsActive: true } ? "true" : "false")
        };

        if (access?.Role is { } role)
        {
            claims.Add(new Claim(AccessClaims.Role, role.ToString()));
        }

        var result = principal.Clone();
        result.AddIdentity(new ClaimsIdentity(claims, AccessClaims.AuthenticationType));
        return result;
    }
}
