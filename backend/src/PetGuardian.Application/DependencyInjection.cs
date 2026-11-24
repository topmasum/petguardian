using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PetGuardian.Application.Interfaces;
using PetGuardian.Application.Services;

namespace PetGuardian.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IPetService, PetService>();
        services.AddScoped<ICaregiverProfileService, CaregiverProfileService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IReviewService, ReviewService>();
        return services;
    }
}
