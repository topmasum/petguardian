using FluentValidation.TestHelper;
using PetGuardian.Application.DTOs.Messaging;
using PetGuardian.Application.DTOs.Notifications;
using PetGuardian.Application.Validators;

namespace PetGuardian.UnitTests;

public class MessagingValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyMessage_IsRejected(string? body) =>
        new SendMessageRequestValidator().TestValidate(new SendMessageRequest(body))
            .ShouldHaveValidationErrorFor(x => x.Body);

    [Fact]
    public void TooLongMessage_IsRejected() =>
        new SendMessageRequestValidator().TestValidate(new SendMessageRequest(new string('a', 2001)))
            .ShouldHaveValidationErrorFor(x => x.Body);

    [Fact]
    public void NormalMessage_Passes() =>
        new SendMessageRequestValidator().TestValidate(new SendMessageRequest("Is 10 AM ok for Bruno?"))
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void MessageLimitOver100_IsRejected() =>
        new MessageListQueryValidator().TestValidate(new MessageListQuery { Limit = 101 })
            .ShouldHaveValidationErrorFor(x => x.Limit);

    [Fact]
    public void NotificationPageSizeOver50_IsRejected() =>
        new NotificationListQueryValidator().TestValidate(new NotificationListQuery { PageSize = 51 })
            .ShouldHaveValidationErrorFor(x => x.PageSize);
}
