using Microsoft.Extensions.DependencyInjection;
using PetGuardian.Application.Interfaces;
using PetGuardian.Application.Services;

namespace PetGuardian.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProfileService, ProfileService>();
        return services;
    }
}
