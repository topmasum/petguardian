using FluentValidation;
using PetGuardian.Application.DTOs.Pets;

namespace PetGuardian.Application.Validators;

public sealed class PetRequestValidator : AbstractValidator<PetRequest>
{
    public PetRequestValidator()
    {
        RuleFor(x => x.Name)
            .Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("Name is required.")
            .MaximumLength(50);

        // Nullable in the request so a missing value is an error, not silently "Dog".
        RuleFor(x => x.Species).NotNull().WithMessage("Species is required.").IsInEnum();
        RuleFor(x => x.Sex).IsInEnum();
        RuleFor(x => x.Breed).MaximumLength(100);

        RuleFor(x => x.DateOfBirth)
            .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow))
            .When(x => x.DateOfBirth.HasValue)
            .WithMessage("Date of birth cannot be in the future.");

        RuleFor(x => x.WeightKg)
            .GreaterThan(0).LessThanOrEqualTo(200)
            .When(x => x.WeightKg.HasValue)
            .WithMessage("Weight must be between 0 and 200 kg.");

        RuleFor(x => x.MedicalNotes).MaximumLength(2000);
        RuleFor(x => x.BehaviorNotes).MaximumLength(2000);
    }
}
