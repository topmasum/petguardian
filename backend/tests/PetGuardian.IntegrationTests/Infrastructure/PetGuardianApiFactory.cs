using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PetGuardian.API.Configuration;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.IntegrationTests.Infrastructure;

/// <summary>
/// Starts the REAL API in memory, swapping only the outer edges:
/// signing key (test key instead of Supabase JWKS) and role lookup (fake list instead of DB).
/// </summary>
public sealed class PetGuardianApiFactory : WebApplicationFactory<Program>
{
    /// <summary>The issuer the API expects, read from the API's own configuration.</summary>
    public string Issuer => Services.GetRequiredService<IConfiguration>()
        .GetSection(SupabaseAuthOptions.SectionName)
        .Get<SupabaseAuthOptions>()!.Issuer;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // Trust the test key instead of downloading Supabase's JWKS.
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.ConfigurationManager = null;
                options.TokenValidationParameters.IssuerSigningKey = TestTokens.SigningKey;
            });

            services.RemoveAll<IUserAccessProvider>();
            services.AddScoped<IUserAccessProvider, FakeUserAccessProvider>();

            services.RemoveAll<IProfileService>();
            services.AddScoped<IProfileService, FakeProfileService>();
        });
    }
}
