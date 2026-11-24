using System.Net;
using System.Net.Http.Headers;
using PetGuardian.IntegrationTests.Infrastructure;

namespace PetGuardian.IntegrationTests;

public class MediaAuthorizationTests(PetGuardianApiFactory factory) : IClassFixture<PetGuardianApiFactory>
{
    private const string Id = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    public static TheoryData<string, string, string, HttpStatusCode> Cases => new()
    {
        { "PUT", "/api/v1/profiles/me/avatar", "owner", HttpStatusCode.OK },
        { "PUT", "/api/v1/profiles/me/avatar", "caregiver", HttpStatusCode.OK },
        { "PUT", "/api/v1/profiles/me/avatar", "newuser", HttpStatusCode.Forbidden },
        { "PUT", "/api/v1/profiles/me/avatar", "none", HttpStatusCode.Unauthorized },
        { "PUT", $"/api/v1/pets/{Id}/photo", "owner", HttpStatusCode.OK },
        { "PUT", $"/api/v1/pets/{Id}/photo", "caregiver", HttpStatusCode.Forbidden },
        { "POST", "/api/v1/caregivers/me/documents", "caregiver", HttpStatusCode.Created },
        { "POST", "/api/v1/caregivers/me/documents", "owner", HttpStatusCode.Forbidden },
        { "GET", "/api/v1/caregivers/me/documents", "caregiver", HttpStatusCode.OK },
        { "GET", $"/api/v1/admin/caregivers/{Id}/documents", "admin", HttpStatusCode.OK },
        { "GET", $"/api/v1/admin/caregivers/{Id}/documents", "caregiver", HttpStatusCode.Forbidden },
        { "GET", $"/api/v1/documents/{Id}/url", "admin", HttpStatusCode.OK },
        { "GET", $"/api/v1/documents/{Id}/url", "none", HttpStatusCode.Unauthorized }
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
            _ => null
        };

        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method is "PUT" or "POST")
        {
            var form = new MultipartFormDataContent();
            var file = new ByteArrayContent([0xFF, 0xD8, 0xFF, 0xE0, 0x00]);
            file.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            form.Add(file, "file", "photo.jpg");
            form.Add(new StringContent("NationalId"), "documentType");
            request.Content = form;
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
