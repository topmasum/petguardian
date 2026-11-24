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

/// <summary>Starts the REAL API in memory, swapping only the outer edges.</summary>
public sealed class PetGuardianApiFactory : WebApplicationFactory<Program>
{
    public string Issuer => Services.GetRequiredService<IConfiguration>()
        .GetSection(SupabaseAuthOptions.SectionName)
        .Get<SupabaseAuthOptions>()!.Issuer;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // No background database work during tests.
        builder.UseSetting("Bookings:ExpiryJobEnabled", "false");

        builder.ConfigureTestServices(services =>
        {
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.ConfigurationManager = null;
                options.TokenValidationParameters.IssuerSigningKey = TestTokens.SigningKey;
            });

            services.RemoveAll<IUserAccessProvider>();
            services.AddScoped<IUserAccessProvider, FakeUserAccessProvider>();

            services.RemoveAll<IProfileService>();
            services.AddScoped<IProfileService, FakeProfileService>();

            services.RemoveAll<IPetService>();
            services.AddScoped<IPetService, FakePetService>();

            services.RemoveAll<ICaregiverProfileService>();
            services.AddScoped<ICaregiverProfileService, FakeCaregiverProfileService>();

            services.RemoveAll<IBookingService>();
            services.AddScoped<IBookingService, FakeBookingService>();

            services.RemoveAll<IReviewService>();
            services.AddScoped<IReviewService, FakeReviewService>();

            services.RemoveAll<IMessagingService>();
            services.AddScoped<IMessagingService, FakeMessagingService>();

            services.RemoveAll<INotificationService>();
            services.AddScoped<INotificationService, FakeNotificationService>();

            services.RemoveAll<IAdminService>();
            services.AddScoped<IAdminService, FakeAdminService>();

            services.RemoveAll<IReportService>();
            services.AddScoped<IReportService, FakeReportService>();

            services.RemoveAll<IMediaService>();
            services.AddScoped<IMediaService, FakeMediaService>();
        });
    }
}
