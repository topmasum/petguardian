using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.IntegrationTests.Infrastructure;

/// <summary>Known test users with fixed ids.</summary>
public static class TestUsers
{
    public static readonly Guid Owner = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid Caregiver = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Admin = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid NewUser = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid Suspended = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid NoProfile = Guid.Parse("99999999-9999-9999-9999-999999999999");
}

/// <summary>Replaces the database lookup of roles with an in-memory list.</summary>
public sealed class FakeUserAccessProvider : IUserAccessProvider
{
    private static readonly Dictionary<Guid, UserAccess> Users = new()
    {
        [TestUsers.Owner] = new(TestUsers.Owner, UserRole.Owner, true),
        [TestUsers.Caregiver] = new(TestUsers.Caregiver, UserRole.Caregiver, true),
        [TestUsers.Admin] = new(TestUsers.Admin, UserRole.Admin, true),
        [TestUsers.NewUser] = new(TestUsers.NewUser, null, true),
        [TestUsers.Suspended] = new(TestUsers.Suspended, UserRole.Owner, false)
        // TestUsers.NoProfile is deliberately missing.
    };

    public Task<UserAccess?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult<UserAccess?>(Users.TryGetValue(userId, out var access) ? access : null);

    public void Invalidate(Guid userId) { }
}
