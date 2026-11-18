using FluentValidation;

namespace PetGuardian.Application.Validators;

/// <summary>Reusable rules shared by several validators.</summary>
public static class CommonRules
{
    public static IRuleBuilderOptions<T, string> ValidFullName<T>(this IRuleBuilder<T, string> rule) =>
        rule.Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Full name is required.")
            .MaximumLength(100);

    /// <summary>Optional; if given: digits with an optional leading +, 7 to 15 digits (e.g. +8801712345678).</summary>
    public static IRuleBuilderOptions<T, string?> ValidPhoneNumber<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Matches(@"^\+?[0-9]{7,15}$")
            .When(_ => true, ApplyConditionTo.CurrentValidator)
            .WithMessage("Phone number must contain 7 to 15 digits, optionally starting with +.");
}
