using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PetGuardian.Application.Interfaces;
using PetGuardian.Infrastructure.Persistence;

namespace PetGuardian.Infrastructure.Authentication;

/// <summary>
/// Reads role + active status from the profiles table, cached for 30 seconds.
/// A suspension or role change therefore takes effect within 30 s (or instantly
/// when the code that made the change calls Invalidate).
/// </summary>
public sealed class UserAccessProvider(AppDbContext db, IMemoryCache cache) : IUserAccessProvider
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);

    private static string Key(Guid userId) => $"user-access:{userId}";

    public async Task<UserAccess?> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue(Key(userId), out UserAccess? cached))
        {
            return cached;
        }

        var access = await db.Profiles
            .AsNoTracking()
            .Where(p => p.Id == userId)
            .Select(p => new UserAccess(p.Id, p.Role, p.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        cache.Set(Key(userId), access, CacheDuration);
        return access;
    }

    public void Invalidate(Guid userId) => cache.Remove(Key(userId));
}
