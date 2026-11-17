namespace PetGuardian.Domain.Enums;

/// <summary>Every kind of admin action we record in the audit log.</summary>
public enum AdminActionType
{
    SuspendUser,
    ReactivateUser,
    ChangeRole,
    ApproveVerification,
    RejectVerification,
    HideReview,
    UnhideReview,
    CancelBooking,
    ResolveReport,
    DismissReport
}
