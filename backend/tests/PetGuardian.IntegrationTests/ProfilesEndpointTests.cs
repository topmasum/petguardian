using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PetGuardian.IntegrationTests;

public class ProfilesEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task GetMe_WithoutToken_Returns401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/profiles/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
