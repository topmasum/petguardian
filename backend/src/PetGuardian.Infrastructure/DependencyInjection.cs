using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PetGuardian.Infrastructure.Persistence;

namespace PetGuardian.Infrastructure;

/// <summary>
/// Registers everything the Infrastructure layer provides.
/// Program.cs only needs: builder.Services.AddInfrastructure();
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            // Read the connection string when the DbContext is first needed,
            // so tests can start the app without real credentials.
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Database")
                ?? throw new InvalidOperationException(
                    "Connection string 'ConnectionStrings:Database' is not configured. " +
                    "Set it with dotnet user-secrets (development) or an environment variable (production).");

            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention();
        });

        return services;
    }
}