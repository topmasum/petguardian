using FluentValidation;
using PetGuardian.Application.DTOs.Messaging;
using PetGuardian.Application.DTOs.Notifications;

namespace PetGuardian.Application.Validators;

public sealed class StartConversationRequestValidator : AbstractValidator<StartConversationRequest>
{
    public StartConversationRequestValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
    }
}

public sealed class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(x => x.Body)
            .Must(b => !string.IsNullOrWhiteSpace(b)).WithMessage("Message cannot be empty.")
            .MaximumLength(2000);
    }
}

public sealed class ConversationListQueryValidator : AbstractValidator<ConversationListQuery>
{
    public ConversationListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}

public sealed class MessageListQueryValidator : AbstractValidator<MessageListQuery>
{
    public MessageListQueryValidator()
    {
        RuleFor(x => x.Limit).InclusiveBetween(1, 100);
    }
}

public sealed class NotificationListQueryValidator : AbstractValidator<NotificationListQuery>
{
    public NotificationListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}
