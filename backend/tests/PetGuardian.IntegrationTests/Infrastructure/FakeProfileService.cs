using PetGuardian.Application.DTOs.Profiles;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.IntegrationTests.Infrastructure;

/// <summary>Returns a profile built from the caller's identity, so no database is needed.</summary>
public sealed class FakeProfileService(ICurrentUser currentUser) : IProfileService
{
    public Task<ProfileDto> GetMyProfileAsync(CancellationToken cancellationToken) =>
        Task.FromResult(new ProfileDto(
            currentUser.UserId, "test@example.com", "Test User",
            currentUser.Role, currentUser.Role is not null,
            null, "Dhaka", null, true, 0m, 0, DateTimeOffset.UtcNow, null));

    public Task<ProfileDto> CompleteOnboardingAsync(OnboardingRequest request, CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<ProfileDto> UpdateMyProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken) =>
        throw new NotSupportedException();
}
