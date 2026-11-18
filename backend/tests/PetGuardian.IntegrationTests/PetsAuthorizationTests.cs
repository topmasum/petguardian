using System.Net;
using System.Net.Http.Headers;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

/// <summary>Only owners may use the pets endpoints.</summary>
public class PetsAuthorizationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    public static TheoryData<string, HttpStatusCode> Cases => new()
    {
        { "owner", HttpStatusCode.OK },
        { "caregiver", HttpStatusCode.Forbidden },
        { "admin", HttpStatusCode.Forbidden },
        { "newuser", HttpStatusCode.Forbidden },
        { "suspended", HttpStatusCode.Forbidden },
        { "none", HttpStatusCode.Unauthorized }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task GetPets_OnlyOwnersAllowed(string who, HttpStatusCode expected)
    {
        Guid? user = who switch
        {
            "owner" => TestUsers.Owner,
            "caregiver" => TestUsers.Caregiver,
            "admin" => TestUsers.Admin,
            "newuser" => TestUsers.NewUser,
            "suspended" => TestUsers.Suspended,
            _ => null
        };

        var client = factory.CreateClient();
        if (user is not null)
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", TestTokens.Create(user.Value, factory.Issuer));
        }

        var response = await client.GetAsync("/api/v1/pets");

        Assert.Equal(expected, response.StatusCode);
    }
}
