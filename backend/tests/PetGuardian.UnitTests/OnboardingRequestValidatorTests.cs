using FluentValidation.TestHelper;
using PetGuardian.Application.DTOs.Profiles;
using PetGuardian.Application.Validators;
using PetGuardian.Domain.Enums;

namespace PetGuardian.UnitTests;

public class OnboardingRequestValidatorTests
{
    private readonly OnboardingRequestValidator _validator = new();

    [Fact]
    public void ValidOwner_Passes()
    {
        var result = _validator.TestValidate(
            new OnboardingRequest(UserRole.Owner, "Rahim Ahmed", "+8801712345678", "Dhaka", "Badda"));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Admin_IsRejected()
    {
        var result = _validator.TestValidate(
            new OnboardingRequest(UserRole.Admin, "Hacker", null, "Dhaka", null));

        result.ShouldHaveValidationErrorFor(x => x.Role);
    }

    [Fact]
    public void Caregiver_WithoutCity_IsRejected()
    {
        var result = _validator.TestValidate(
            new OnboardingRequest(UserRole.Caregiver, "Karim", null, "  ", null));

        result.ShouldHaveValidationErrorFor(x => x.City);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyName_IsRejected(string name)
    {
        var result = _validator.TestValidate(
            new OnboardingRequest(UserRole.Owner, name, null, null, null));

        result.ShouldHaveValidationErrorFor(x => x.FullName);
    }

    [Theory]
    [InlineData("abc123")]
    [InlineData("123")]
    [InlineData("+88-017-1234")]
    public void BadPhone_IsRejected(string phone)
    {
        var result = _validator.TestValidate(
            new OnboardingRequest(UserRole.Owner, "Rahim", phone, null, null));

        result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
    }
}
