using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Interfaces;

/// <summary>Who is calling the API right now. Implemented in the API layer.</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <summary>The Supabase user id (JWT "sub"). Throws if nobody is logged in.</summary>
    Guid UserId { get; }

    /// <summary>Role loaded from OUR database. Null = onboarding not finished.</summary>
    UserRole? Role { get; }
}
