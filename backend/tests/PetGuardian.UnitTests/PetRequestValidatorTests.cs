using FluentValidation.TestHelper;
using PetGuardian.Application.DTOs.Pets;
using PetGuardian.Application.Validators;
using PetGuardian.Domain.Enums;

namespace PetGuardian.UnitTests;

public class PetRequestValidatorTests
{
    private readonly PetRequestValidator _validator = new();

    private static PetRequest Valid() =>
        new("Bruno", PetSpecies.Dog, "Labrador", PetSex.Male, new DateOnly(2021, 5, 10), 28.5m, true, null, null);

    [Fact]
    public void ValidPet_Passes() =>
        _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void MissingSpecies_IsRejected() =>
        _validator.TestValidate(Valid() with { Species = null }).ShouldHaveValidationErrorFor(x => x.Species);

    [Fact]
    public void EmptyName_IsRejected() =>
        _validator.TestValidate(Valid() with { Name = " " }).ShouldHaveValidationErrorFor(x => x.Name);

    [Fact]
    public void FutureBirthday_IsRejected() =>
        _validator.TestValidate(Valid() with { DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5) })
                  .ShouldHaveValidationErrorFor(x => x.DateOfBirth);

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(250)]
    public void BadWeight_IsRejected(decimal weight) =>
        _validator.TestValidate(Valid() with { WeightKg = weight }).ShouldHaveValidationErrorFor(x => x.WeightKg);
}
