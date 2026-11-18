using PetGuardian.Application.DTOs.Profiles;

namespace PetGuardian.Application.Interfaces;

public interface IProfileService
{
    Task<ProfileDto> GetMyProfileAsync(CancellationToken cancellationToken);
    Task<ProfileDto> CompleteOnboardingAsync(OnboardingRequest request, CancellationToken cancellationToken);
    Task<ProfileDto> UpdateMyProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken);
}
