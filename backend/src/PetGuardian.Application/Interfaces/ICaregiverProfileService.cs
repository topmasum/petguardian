using PetGuardian.Application.DTOs.Caregivers;
using PetGuardian.Application.DTOs.Common;

namespace PetGuardian.Application.Interfaces;

public interface ICaregiverProfileService
{
    Task<PagedResult<CaregiverSummaryDto>> SearchAsync(CaregiverSearchQuery query, CancellationToken ct);
    Task<CaregiverDetailDto> GetPublicAsync(Guid id, CancellationToken ct);
    Task<CaregiverDetailDto> GetMineAsync(CancellationToken ct);
    Task<CaregiverDetailDto> UpdateMineAsync(UpdateCaregiverProfileRequest request, CancellationToken ct);
    Task<CaregiverDetailDto> SetServicesAsync(SetServicesRequest request, CancellationToken ct);
    Task<CaregiverDetailDto> SetAvailabilityAsync(SetAvailabilityRequest request, CancellationToken ct);
    Task<CaregiverDetailDto> SubmitForVerificationAsync(CancellationToken ct);
}
