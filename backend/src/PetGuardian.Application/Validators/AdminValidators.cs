using FluentValidation;
using PetGuardian.Application.DTOs.Admin;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reports;

namespace PetGuardian.Application.Validators;

/// <summary>Shared paging rules. Concrete validators below inherit them.</summary>
public abstract class PagedQueryValidator<T> : AbstractValidator<T> where T : PagedQuery
{
    protected PagedQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class AdminUserQueryValidator : PagedQueryValidator<AdminUserQuery>
{
    public AdminUserQueryValidator() => RuleFor(x => x.Search).MaximumLength(100);
}

public sealed class AdminVerificationQueryValidator : PagedQueryValidator<AdminVerificationQuery>
{
    public AdminVerificationQueryValidator() => RuleFor(x => x.Status).IsInEnum();
}

public sealed class AdminReviewQueryValidator : PagedQueryValidator<AdminReviewQuery> { }

public sealed class AdminReportQueryValidator : PagedQueryValidator<AdminReportQuery> { }

public sealed class AdminBookingQueryValidator : PagedQueryValidator<AdminBookingQuery> { }

public sealed class AdminAuditQueryValidator : PagedQueryValidator<AdminAuditQuery>
{
    public AdminAuditQueryValidator() => RuleFor(x => x.TargetType).MaximumLength(50);
}

public sealed class AdminReasonRequestValidator : AbstractValidator<AdminReasonRequest>
{
    public AdminReasonRequestValidator()
    {
        RuleFor(x => x.Reason)
            .Must(r => !string.IsNullOrWhiteSpace(r)).WithMessage("A reason is required.")
            .MaximumLength(500);
    }
}

public sealed class AdminNoteRequestValidator : AbstractValidator<AdminNoteRequest>
{
    public AdminNoteRequestValidator() => RuleFor(x => x.Note).MaximumLength(1000);
}

public sealed class CreateReportRequestValidator : AbstractValidator<CreateReportRequest>
{
    public CreateReportRequestValidator()
    {
        RuleFor(x => x.TargetType).NotNull().IsInEnum();
        RuleFor(x => x.TargetId).NotEmpty();
        RuleFor(x => x.Reason)
            .Must(r => !string.IsNullOrWhiteSpace(r)).WithMessage("A reason is required.")
            .MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}
