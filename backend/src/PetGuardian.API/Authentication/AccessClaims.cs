using System.Security.Claims;
using PetGuardian.Domain.Enums;

namespace PetGuardian.API.Authentication;

/// <summary>
/// Our own claims, added by UserAccessClaimsTransformation after the JWT is verified.
/// They live in a separate identity so nothing inside the token can impersonate them.
/// </summary>
public static class AccessClaims
{
    public const string AuthenticationType = "PetGuardianAccess";
    public const string Role = "pg_role";
    public const string Active = "pg_active";

    private static ClaimsIdentity? AccessIdentity(ClaimsPrincipal user) =>
        user.Identities.FirstOrDefault(i => i.AuthenticationType == AuthenticationType);

    public static bool IsActive(ClaimsPrincipal user) =>
        AccessIdentity(user)?.FindFirst(Active)?.Value == "true";

    public static UserRole? GetRole(ClaimsPrincipal user) =>
        Enum.TryParse<UserRole>(AccessIdentity(user)?.FindFirst(Role)?.Value, out var role) ? role : null;

    public static bool HasRole(ClaimsPrincipal user, UserRole role) =>
        IsActive(user) && GetRole(user) == role;
}
