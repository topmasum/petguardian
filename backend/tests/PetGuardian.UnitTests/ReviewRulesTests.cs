using FluentValidation.TestHelper;
using PetGuardian.Application.DTOs.Reviews;
using PetGuardian.Application.Validators;
using PetGuardian.Domain.Enums;
using PetGuardian.Domain.Reviews;

namespace PetGuardian.UnitTests;

public class ReviewRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(BookingStatus.Completed, 1, true)]
    [InlineData(BookingStatus.Completed, 30, true)]
    [InlineData(BookingStatus.Completed, 31, false)]
    [InlineData(BookingStatus.Accepted, 1, false)]
    [InlineData(BookingStatus.Cancelled, 1, false)]
    public void CanReview_OnlyCompletedWithin30Days(BookingStatus status, int daysAgo, bool expected) =>
        Assert.Equal(expected, ReviewRules.CanReview(status, Now.AddDays(-daysAgo), Now));

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Rating_OutOfRange_IsRejected(int rating) =>
        new CreateReviewRequestValidator().TestValidate(new CreateReviewRequest(rating, null))
            .ShouldHaveValidationErrorFor(x => x.Rating);

    [Fact]
    public void LongComment_IsRejected() =>
        new CreateReviewRequestValidator().TestValidate(new CreateReviewRequest(5, new string('a', 1001)))
            .ShouldHaveValidationErrorFor(x => x.Comment);

    [Fact]
    public void ValidReview_Passes() =>
        new CreateReviewRequestValidator().TestValidate(new CreateReviewRequest(4, "Very caring with Bruno."))
            .ShouldNotHaveAnyValidationErrors();
}
