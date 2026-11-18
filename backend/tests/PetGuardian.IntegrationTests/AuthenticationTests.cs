using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

/// <summary>Real HTTP requests against the in-memory API: who gets in, who doesn't.</summary>
public class AuthenticationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    private const string MeUrl = "/api/v1/profiles/me";

    private async Task<HttpResponseMessage> GetMeAsync(string? token)
    {
        var client = factory.CreateClient();
        if (token is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return await client.GetAsync(MeUrl);
    }

    // ---------- 401: we don't know who you are ----------

    [Fact]
    public async Task NoToken_Returns401()
    {
        var response = await GetMeAsync(null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GarbageToken_Returns401()
    {
        var response = await GetMeAsync("not-a-real-jwt");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task TokenSignedWithAnotherKey_Returns401()
    {
        var forged = TestTokens.Create(TestUsers.Owner, factory.Issuer, signingKey: TestTokens.CreateKey());
        var response = await GetMeAsync(forged);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ExpiredToken_Returns401()
    {
        var expired = TestTokens.Create(TestUsers.Owner, factory.Issuer, expires: DateTime.UtcNow.AddMinutes(-5));
        var response = await GetMeAsync(expired);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task TokenFromAnotherIssuer_Returns401()
    {
        var token = TestTokens.Create(TestUsers.Owner, "https://evil.example.com/auth/v1");
        var response = await GetMeAsync(token);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task TokenWithWrongAudience_Returns401()
    {
        var token = TestTokens.Create(TestUsers.Owner, factory.Issuer, audience: "anon");
        var response = await GetMeAsync(token);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- 403: we know you, but you're not allowed ----------

    [Fact]
    public async Task SuspendedUser_Returns403()
    {
        var response = await GetMeAsync(TestTokens.Create(TestUsers.Suspended, factory.Issuer));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UserWithoutProfile_Returns403()
    {
        var response = await GetMeAsync(TestTokens.Create(TestUsers.NoProfile, factory.Issuer));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------- 200: allowed ----------

    [Fact]
    public async Task ValidOwner_Returns200_WithRoleFromDatabase()
    {
        var response = await GetMeAsync(TestTokens.Create(TestUsers.Owner, factory.Issuer));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Owner", body.GetProperty("role").GetString());   // not "authenticated" from the token
    }

    [Fact]
    public async Task NewUser_Returns200_NotOnboarded()
    {
        var response = await GetMeAsync(TestTokens.Create(TestUsers.NewUser, factory.Issuer));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(body.GetProperty("isOnboarded").GetBoolean());
    }
}
