using PetGuardian.Application.Services;

namespace PetGuardian.UnitTests;

public class ReviewShortNameTests
{
    [Theory]
    [InlineData("Karim Hossain", "Karim H.")]
    [InlineData("  Nadia   binte  islam ", "Nadia I.")]
    [InlineData("Masum", "Masum")]
    [InlineData("", "PetGuardian user")]
    public void ShortName_HidesFullName(string input, string expected) =>
        Assert.Equal(expected, ReviewService.ShortName(input));
}
