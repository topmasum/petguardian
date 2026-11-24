using PetGuardian.Domain.Enums;

namespace PetGuardian.Domain.Admin;

/// <summary>Pure moderation rules, easy to unit test.</summary>
public static class ModerationRules
{
    /// <summary>An admin cannot suspend themselves or another admin.</summary>
    public static bool CanSuspend(Guid adminId, Guid targetId, UserRole? targetRole) =>
        adminId != targetId && targetRole != UserRole.Admin;

    /// <summary>Only open reports can be resolved or dismissed.</summary>
    public static bool IsOpen(ReportStatus status) =>
        status is ReportStatus.Open or ReportStatus.UnderReview;
}
