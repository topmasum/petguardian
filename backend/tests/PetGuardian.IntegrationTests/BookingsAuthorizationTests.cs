using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

public class BookingsAuthorizationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    private const string Id = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    public static TheoryData<string, string, string, HttpStatusCode> Cases => new()
    {
        { "POST", "/api/v1/bookings", "owner", HttpStatusCode.Created },
        { "POST", "/api/v1/bookings", "caregiver", HttpStatusCode.Forbidden },
        { "POST", "/api/v1/bookings", "admin", HttpStatusCode.Forbidden },
        { "POST", "/api/v1/bookings", "none", HttpStatusCode.Unauthorized },
        { "GET", "/api/v1/bookings", "owner", HttpStatusCode.OK },
        { "GET", "/api/v1/bookings", "caregiver", HttpStatusCode.OK },
        { "GET", "/api/v1/bookings", "newuser", HttpStatusCode.Forbidden },
        { "POST", $"/api/v1/bookings/{Id}/accept", "caregiver", HttpStatusCode.OK },
        { "POST", $"/api/v1/bookings/{Id}/accept", "owner", HttpStatusCode.Forbidden },
        { "POST", $"/api/v1/bookings/{Id}/start", "owner", HttpStatusCode.Forbidden },
        { "POST", $"/api/v1/bookings/{Id}/complete", "owner", HttpStatusCode.Forbidden },
        { "POST", $"/api/v1/bookings/{Id}/cancel", "owner", HttpStatusCode.OK },
        { "POST", $"/api/v1/bookings/{Id}/cancel", "suspended", HttpStatusCode.Forbidden }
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
            request.Content = JsonContent.Create(new
            {
                caregiverId = Guid.NewGuid(),
                serviceId = Guid.NewGuid(),
                startsAt = DateTimeOffset.UtcNow.AddDays(2),
                endsAt = DateTimeOffset.UtcNow.AddDays(2).AddHours(2),
                petIds = new[] { Guid.NewGuid() }
            });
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
