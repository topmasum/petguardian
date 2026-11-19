using FluentValidation;
using PetGuardian.Application.DTOs.Bookings;

namespace PetGuardian.Application.Validators;

public sealed class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.CaregiverId).NotEmpty();
        RuleFor(x => x.ServiceId).NotEmpty();

        RuleFor(x => x.StartsAt)
            .Must(s => s > DateTimeOffset.UtcNow.AddMinutes(30))
            .WithMessage("A booking must start at least 30 minutes from now.")
            .Must(s => s < DateTimeOffset.UtcNow.AddDays(180))
            .WithMessage("A booking cannot start more than 180 days ahead.");

        RuleFor(x => x.EndsAt)
            .GreaterThan(x => x.StartsAt).WithMessage("End time must be after start time.");

        RuleFor(x => x.EndsAt)
            .Must((x, end) => end - x.StartsAt >= TimeSpan.FromMinutes(15) && end - x.StartsAt <= TimeSpan.FromDays(30))
            .When(x => x.EndsAt > x.StartsAt)
            .WithMessage("A booking must last between 15 minutes and 30 days.");

        RuleFor(x => x.PetIds)
            .NotNull()
            .Must(p => p is null || (p.Count >= 1 && p.Count <= 5)).WithMessage("Choose between 1 and 5 pets.")
            .Must(p => p is null || p.Distinct().Count() == p.Count).WithMessage("A pet can only be added once.")
            .Must(p => p is null || p.All(id => id != Guid.Empty)).WithMessage("Invalid pet id.");

        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

public sealed class BookingListQueryValidator : AbstractValidator<BookingListQuery>
{
    public BookingListQueryValidator()
    {
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}
