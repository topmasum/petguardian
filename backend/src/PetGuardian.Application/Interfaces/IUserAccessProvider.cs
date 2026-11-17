using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Interfaces;

/// <summary>Access facts about a user, read from the profiles table.</summary>
public sealed record UserAccess(Guid UserId, UserRole? Role, bool IsActive);

/// <summary>Looks up a user's role and active status (cached briefly).</summary>
public interface IUserAccessProvider
{
    Task<UserAccess?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Forget the cached value, e.g. right after a role change or suspension.</summary>
    void Invalidate(Guid userId);
}
