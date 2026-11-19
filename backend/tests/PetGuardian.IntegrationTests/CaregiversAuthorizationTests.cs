using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

public class CaregiversAuthorizationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    public static TheoryData<string, string, string, HttpStatusCode> Cases => new()
    {
        // Search / public profile: any ONBOARDED user
        { "GET", "/api/v1/caregivers", "owner", HttpStatusCode.OK },
        { "GET", "/api/v1/caregivers", "caregiver", HttpStatusCode.OK },
        { "GET", "/api/v1/caregivers", "newuser", HttpStatusCode.Forbidden },
        { "GET", "/api/v1/caregivers", "none", HttpStatusCode.Unauthorized },
        // Own profile management: caregivers only
        { "GET", "/api/v1/caregivers/me", "caregiver", HttpStatusCode.OK },
        { "GET", "/api/v1/caregivers/me", "owner", HttpStatusCode.Forbidden },
        { "GET", "/api/v1/caregivers/me", "admin", HttpStatusCode.Forbidden },
        { "PUT", "/api/v1/caregivers/me/services", "owner", HttpStatusCode.Forbidden },
        { "PUT", "/api/v1/caregivers/me/availability", "owner", HttpStatusCode.Forbidden },
        { "POST", "/api/v1/caregivers/me/submit-verification", "owner", HttpStatusCode.Forbidden },
        { "POST", "/api/v1/caregivers/me/submit-verification", "suspended", HttpStatusCode.Forbidden }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Endpoint_EnforcesRole(string method, string url, string who, HttpStatusCode expected)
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

        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method != "GET") request.Content = JsonContent.Create(new { });
        if (user is not null)
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", TestTokens.Create(user.Value, factory.Issuer));
        }

        var response = await factory.CreateClient().SendAsync(request);

        Assert.Equal(expected, response.StatusCode);
    }
}
