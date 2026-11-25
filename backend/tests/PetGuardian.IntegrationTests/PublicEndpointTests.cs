using System.Net;
using System.Net.Http.Headers;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

public class PublicEndpointTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    [Fact]
    public async Task Reviews_WorkWithoutLogin()
    {
        var response = await factory.CreateClient().GetAsync("/api/v1/public/reviews");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Reviews_WorkForNewUserWithoutRole()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/public/reviews");
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", TestTokens.Create(TestUsers.NewUser, factory.Issuer));
        var response = await factory.CreateClient().SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
