using FluentValidation.TestHelper;
using PetGuardian.Application.DTOs.Admin;
using PetGuardian.Application.DTOs.Reports;
using PetGuardian.Application.Validators;
using PetGuardian.Domain.Admin;
using PetGuardian.Domain.Enums;

namespace PetGuardian.UnitTests;

public class AdminRulesTests
{
    private static readonly Guid AdminId = Guid.NewGuid();

    [Fact]
    public void Admin_CanSuspendOwner() => Assert.True(ModerationRules.CanSuspend(AdminId, Guid.NewGuid(), UserRole.Owner));

    [Fact]
    public void Admin_CannotSuspendSelf() => Assert.False(ModerationRules.CanSuspend(AdminId, AdminId, UserRole.Admin));

    [Fact]
    public void Admin_CannotSuspendAnotherAdmin() => Assert.False(ModerationRules.CanSuspend(AdminId, Guid.NewGuid(), UserRole.Admin));

    [Theory]
    [InlineData(ReportStatus.Open, true)]
    [InlineData(ReportStatus.UnderReview, true)]
    [InlineData(ReportStatus.Resolved, false)]
    [InlineData(ReportStatus.Dismissed, false)]
    public void OnlyOpenReports_CanBeClosed(ReportStatus status, bool expected) =>
        Assert.Equal(expected, ModerationRules.IsOpen(status));

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void MissingReason_IsRejected(string? reason) =>
        new AdminReasonRequestValidator().TestValidate(new AdminReasonRequest(reason)).ShouldHaveValidationErrorFor(x => x.Reason);

    [Fact]
    public void AdminPageSizeOver100_IsRejected() =>
        new AdminUserQueryValidator().TestValidate(new AdminUserQuery { PageSize = 101 }).ShouldHaveValidationErrorFor(x => x.PageSize);

    [Fact]
    public void Report_WithoutTargetType_IsRejected() =>
        new CreateReportRequestValidator().TestValidate(new CreateReportRequest(null, Guid.NewGuid(), "Spam", null))
            .ShouldHaveValidationErrorFor(x => x.TargetType);

    [Fact]
    public void ValidReport_Passes() =>
        new CreateReportRequestValidator().TestValidate(new CreateReportRequest(ReportTargetType.Review, Guid.NewGuid(), "Abusive language", null))
            .ShouldNotHaveAnyValidationErrors();
}
