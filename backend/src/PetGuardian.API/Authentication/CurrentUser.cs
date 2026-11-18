using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.API.Authentication;

/// <summary>Reads the caller's identity from the current HTTP request.</summary>
public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private System.Security.Claims.ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public Guid UserId =>
        Guid.TryParse(User?.FindFirst("sub")?.Value, out var id)
            ? id
            : throw new InvalidOperationException("No authenticated user in the current request.");

    public UserRole? Role => User is null ? null : AccessClaims.GetRole(User);
}
