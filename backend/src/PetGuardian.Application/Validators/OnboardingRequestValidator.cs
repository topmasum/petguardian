using FluentValidation;
using PetGuardian.Application.DTOs.Profiles;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Validators;

public sealed class OnboardingRequestValidator : AbstractValidator<OnboardingRequest>
{
    public OnboardingRequestValidator()
    {
        // Users may only choose Owner or Caregiver. Admin is granted by admins only.
        RuleFor(x => x.Role)
            .Must(r => r is UserRole.Owner or UserRole.Caregiver)
            .WithMessage("Role must be Owner or Caregiver.");

        RuleFor(x => x.FullName).ValidFullName();
        RuleFor(x => x.PhoneNumber).ValidPhoneNumber();
        RuleFor(x => x.Area).MaximumLength(100);

        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.City)
            .NotEmpty()
            .When(x => x.Role == UserRole.Caregiver)
            .WithMessage("City is required for caregivers.");
    }
}
