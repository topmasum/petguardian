using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

public class ReviewsAuthorizationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    private const string BookingUrl = "/api/v1/bookings/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/reviews";
    private const string ProfileUrl = "/api/v1/profiles/22222222-2222-2222-2222-222222222222/reviews";

    public static TheoryData<string, string, string, HttpStatusCode> Cases => new()
    {
        { "POST", BookingUrl, "owner", HttpStatusCode.Created },
        { "POST", BookingUrl, "caregiver", HttpStatusCode.Created },
        { "POST", BookingUrl, "newuser", HttpStatusCode.Forbidden },
        { "POST", BookingUrl, "suspended", HttpStatusCode.Forbidden },
        { "POST", BookingUrl, "none", HttpStatusCode.Unauthorized },
        { "GET", BookingUrl, "caregiver", HttpStatusCode.OK },
        { "GET", ProfileUrl, "owner", HttpStatusCode.OK },
        { "GET", ProfileUrl, "newuser", HttpStatusCode.Forbidden },
        { "GET", ProfileUrl, "none", HttpStatusCode.Unauthorized }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Endpoint_EnforcesRole(string method, string url, string who, HttpStatusCode expected)
    {
        Guid? user = who switch
        {
            "owner" => TestUsers.Owner,
            "caregiver" => TestUsers.Caregiver,
            "newuser" => TestUsers.NewUser,
            "suspended" => TestUsers.Suspended,
            _ => null
        };

        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method == "POST")
        {
            request.Content = JsonContent.Create(new { rating = 5, comment = "Great!" });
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
