using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PetGuardian.Application.Interfaces;
using PetGuardian.Infrastructure.Authentication;
using PetGuardian.Infrastructure.Persistence;
using PetGuardian.Infrastructure.Storage;

namespace PetGuardian.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Database")
                ?? throw new InvalidOperationException(
                    "Connection string 'ConnectionStrings:Database' is not configured. " +
                    "Set it with dotnet user-secrets (development) or an environment variable (production).");

            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention();
        });

        // Application services talk to the database through this interface.
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddMemoryCache();
        services.AddScoped<IUserAccessProvider, UserAccessProvider>();

        // Supabase Storage over HTTP (typed HttpClient, pooled connections).
        services.AddHttpClient<IFileStorage, SupabaseFileStorage>(c => c.Timeout = TimeSpan.FromSeconds(30));

        return services;
    }
}
