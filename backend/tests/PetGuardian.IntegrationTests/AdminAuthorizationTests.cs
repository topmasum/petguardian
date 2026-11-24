using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

/// <summary>Admin endpoints are for admins only; reports are for any onboarded user.</summary>
public class AdminAuthorizationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    private const string Id = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    public static TheoryData<string, string, string, HttpStatusCode> Cases => new()
    {
        { "GET", "/api/v1/admin/stats", "admin", HttpStatusCode.OK },
        { "GET", "/api/v1/admin/stats", "owner", HttpStatusCode.Forbidden },
        { "GET", "/api/v1/admin/stats", "caregiver", HttpStatusCode.Forbidden },
        { "GET", "/api/v1/admin/stats", "none", HttpStatusCode.Unauthorized },
        { "GET", "/api/v1/admin/users", "admin", HttpStatusCode.OK },
        { "POST", $"/api/v1/admin/users/{Id}/suspend", "admin", HttpStatusCode.NoContent },
        { "POST", $"/api/v1/admin/users/{Id}/suspend", "owner", HttpStatusCode.Forbidden },
        { "POST", $"/api/v1/admin/users/{Id}/reactivate", "admin", HttpStatusCode.NoContent },
        { "GET", "/api/v1/admin/verifications", "admin", HttpStatusCode.OK },
        { "POST", $"/api/v1/admin/caregivers/{Id}/approve", "admin", HttpStatusCode.NoContent },
        { "POST", $"/api/v1/admin/caregivers/{Id}/approve", "caregiver", HttpStatusCode.Forbidden },
        { "POST", $"/api/v1/admin/reviews/{Id}/hide", "admin", HttpStatusCode.NoContent },
        { "GET", "/api/v1/admin/reports", "admin", HttpStatusCode.OK },
        { "POST", $"/api/v1/admin/reports/{Id}/resolve", "admin", HttpStatusCode.NoContent },
        { "GET", "/api/v1/admin/bookings", "admin", HttpStatusCode.OK },
        { "GET", "/api/v1/admin/audit-log", "admin", HttpStatusCode.OK },
        { "GET", "/api/v1/admin/audit-log", "suspended", HttpStatusCode.Forbidden },
        { "POST", "/api/v1/reports", "owner", HttpStatusCode.Created },
        { "POST", "/api/v1/reports", "caregiver", HttpStatusCode.Created },
        { "POST", "/api/v1/reports", "newuser", HttpStatusCode.Forbidden },
        { "POST", "/api/v1/reports", "none", HttpStatusCode.Unauthorized }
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
        if (method == "POST")
        {
            request.Content = url == "/api/v1/reports"
                ? JsonContent.Create(new { targetType = "Profile", targetId = Guid.NewGuid(), reason = "Spam" })
                : JsonContent.Create(new { reason = "Test reason", note = "ok" });
        }
        if (user is not null)
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", TestTokens.Create(user.Value, factory.Issuer));
        }

        var response = await factory.CreateClient().SendAsync(request);

        Assert.Equal(expected, response.StatusCode);
    }
}
