using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

public class MessagingAuthorizationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    private const string Conv = "/api/v1/conversations/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    public static TheoryData<string, string, string, HttpStatusCode> Cases => new()
    {
        { "POST", "/api/v1/conversations", "owner", HttpStatusCode.Created },
        { "POST", "/api/v1/conversations", "newuser", HttpStatusCode.Forbidden },
        { "GET", "/api/v1/conversations", "caregiver", HttpStatusCode.OK },
        { "GET", "/api/v1/conversations", "none", HttpStatusCode.Unauthorized },
        { "GET", $"{Conv}/messages", "owner", HttpStatusCode.OK },
        { "POST", $"{Conv}/messages", "caregiver", HttpStatusCode.Created },
        { "POST", $"{Conv}/messages", "suspended", HttpStatusCode.Forbidden },
        { "POST", $"{Conv}/read", "owner", HttpStatusCode.NoContent },
        { "GET", "/api/v1/notifications", "owner", HttpStatusCode.OK },
        { "GET", "/api/v1/notifications/unread-count", "caregiver", HttpStatusCode.OK },
        { "GET", "/api/v1/notifications", "newuser", HttpStatusCode.Forbidden },
        { "GET", "/api/v1/notifications", "none", HttpStatusCode.Unauthorized },
        { "POST", "/api/v1/notifications/read-all", "admin", HttpStatusCode.NoContent }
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
        if (method == "POST" && url == "/api/v1/conversations")
        {
            request.Content = JsonContent.Create(new { bookingId = Guid.NewGuid() });
        }
        else if (method == "POST" && url.EndsWith("/messages"))
        {
            request.Content = JsonContent.Create(new { body = "Hello" });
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
