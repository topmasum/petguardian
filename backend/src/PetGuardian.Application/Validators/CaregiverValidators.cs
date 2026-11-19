using FluentValidation;
using PetGuardian.Application.DTOs.Caregivers;

namespace PetGuardian.Application.Validators;

public sealed class CaregiverSearchQueryValidator : AbstractValidator<CaregiverSearchQuery>
{
    private static readonly string[] Sorts = ["rating", "price", "experience"];

    public CaregiverSearchQueryValidator()
    {
        RuleFor(x => x.Service).IsInEnum().When(x => x.Service.HasValue);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.Area).MaximumLength(100);
        RuleFor(x => x.MinPrice).Must(p => p is null || p >= 0).WithMessage("minPrice cannot be negative.");
        RuleFor(x => x.MaxPrice).Must((q, p) => p is null || p >= (q.MinPrice ?? 0))
            .WithMessage("maxPrice must be greater than or equal to minPrice.");
        RuleFor(x => x.MinRating).Must(r => r is null || (r >= 0 && r <= 5))
            .WithMessage("minRating must be between 0 and 5.");
        RuleFor(x => x.Sort).Must(s => s is null || Sorts.Contains(s.ToLowerInvariant()))
            .WithMessage("sort must be rating, price or experience.");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}

public sealed class UpdateCaregiverProfileRequestValidator : AbstractValidator<UpdateCaregiverProfileRequest>
{
    public UpdateCaregiverProfileRequestValidator()
    {
        RuleFor(x => x.Bio).NotNull().MaximumLength(2000);
        RuleFor(x => x.YearsOfExperience).InclusiveBetween(0, 80);
        RuleFor(x => x.City).Must(c => !string.IsNullOrWhiteSpace(c)).WithMessage("City is required.")
            .MaximumLength(100);
        RuleFor(x => x.Area).MaximumLength(100);
    }
}

public sealed class ServiceRequestValidator : AbstractValidator<ServiceRequest>
{
    public ServiceRequestValidator()
    {
        RuleFor(x => x.ServiceType).NotNull().WithMessage("Service type is required.").IsInEnum();
        RuleFor(x => x.PriceUnit).NotNull().WithMessage("Price unit is required.").IsInEnum();
        RuleFor(x => x.Price).GreaterThan(0).LessThanOrEqualTo(100000);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}

public sealed class SetServicesRequestValidator : AbstractValidator<SetServicesRequest>
{
    public SetServicesRequestValidator()
    {
        RuleFor(x => x.Services).NotNull()
            .Must(s => s is null || s.Count <= 7).WithMessage("At most 7 services.");

        RuleFor(x => x.Services)
            .Must(s => s.Where(i => i.ServiceType.HasValue).GroupBy(i => i.ServiceType).All(g => g.Count() == 1))
            .When(x => x.Services is not null)
            .WithMessage("Each service type can be listed only once.");

        RuleForEach(x => x.Services).SetValidator(new ServiceRequestValidator());
    }
}

public sealed class SetAvailabilityRequestValidator : AbstractValidator<SetAvailabilityRequest>
{
    public SetAvailabilityRequestValidator()
    {
        RuleFor(x => x.Slots).NotNull()
            .Must(s => s is null || s.Count <= 28).WithMessage("At most 28 time slots.");

        RuleForEach(x => x.Slots).ChildRules(slot =>
        {
            slot.RuleFor(s => s.DayOfWeek).IsInEnum();
            slot.RuleFor(s => s.EndTime).GreaterThan(s => s.StartTime)
                .WithMessage("End time must be after start time.");
        });

        RuleFor(x => x.Slots).Must(NotOverlap)
            .When(x => x.Slots is not null)
            .WithMessage("Time slots on the same day must not overlap.");
    }

    private static bool NotOverlap(IReadOnlyList<AvailabilitySlotDto> slots) =>
        slots.GroupBy(s => s.DayOfWeek).All(day =>
        {
            var ordered = day.OrderBy(s => s.StartTime).ToList();
            for (var i = 1; i < ordered.Count; i++)
            {
                if (ordered[i].StartTime < ordered[i - 1].EndTime) return false;
            }
            return true;
        });
}
