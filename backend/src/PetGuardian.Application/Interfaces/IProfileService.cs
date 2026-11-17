using PetGuardian.Application.DTOs.Profiles;

namespace PetGuardian.Application.Interfaces;

public interface IProfileService
{
    Task<ProfileDto> GetMyProfileAsync(CancellationToken cancellationToken);
}
