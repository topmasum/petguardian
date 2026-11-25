using FluentValidation;
using PetGuardian.Application.DTOs.Reviews;

namespace PetGuardian.Application.Validators;

public sealed class CreateReviewRequestValidator : AbstractValidator<CreateReviewRequest>
{
    public CreateReviewRequestValidator()
    {
        RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");
        RuleFor(x => x.Comment).MaximumLength(1000);
    }
}

public sealed class ReviewListQueryValidator : AbstractValidator<ReviewListQuery>
{
    public ReviewListQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}

public sealed class ReviewHighlightsQueryValidator : AbstractValidator<ReviewHighlightsQuery>
{
    public ReviewHighlightsQueryValidator()
    {
        RuleFor(x => x.Limit).InclusiveBetween(1, 12);
    }
}
