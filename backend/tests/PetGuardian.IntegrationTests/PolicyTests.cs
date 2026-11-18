using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using PetGuardian.API.Authentication;
using PetGuardian.API.Configuration;
using PetGuardian.Domain.Enums;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

/// <summary>Checks each authorization policy's decision directly.</summary>
public class PolicyTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    [Theory]
    [InlineData(Policies.Admin, UserRole.Admin, true, true)]
    [InlineData(Policies.Admin, UserRole.Owner, true, false)]
    [InlineData(Policies.Admin, UserRole.Admin, false, false)]      // suspended admin
    [InlineData(Policies.Owner, UserRole.Owner, true, true)]
    [InlineData(Policies.Owner, UserRole.Caregiver, true, false)]
    [InlineData(Policies.Caregiver, UserRole.Caregiver, true, true)]
    [InlineData(Policies.Caregiver, UserRole.Owner, true, false)]
    [InlineData(Policies.Onboarded, UserRole.Owner, true, true)]
    [InlineData(Policies.Onboarded, null, true, false)]             // no role yet
    [InlineData(Policies.ActiveUser, null, true, true)]
    [InlineData(Policies.ActiveUser, UserRole.Owner, false, false)] // suspended
    public async Task Policy_MakesCorrectDecision(string policy, UserRole? role, bool isActive, bool expected)
    {
        using var scope = factory.Services.CreateScope();
        var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();

        var result = await authorization.AuthorizeAsync(BuildUser(role, isActive), policy);

        Assert.Equal(expected, result.Succeeded);
    }

    /// <summary>A user exactly as our claims transformation would produce it.</summary>
    private static ClaimsPrincipal BuildUser(UserRole? role, bool isActive)
    {
        var tokenIdentity = new ClaimsIdentity([new Claim("sub", Guid.NewGuid().ToString())], "Bearer");

        var accessClaims = new List<Claim> { new(AccessClaims.Active, isActive ? "true" : "false") };
        if (role is not null)
        {
            accessClaims.Add(new Claim(AccessClaims.Role, role.Value.ToString()));
        }

        return new ClaimsPrincipal([tokenIdentity, new ClaimsIdentity(accessClaims, AccessClaims.AuthenticationType)]);
    }
}
