using PetGuardian.Application.DTOs.Caregivers;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.IntegrationTests.Infrastructure;

public sealed class FakeCaregiverProfileService(ICurrentUser currentUser) : ICaregiverProfileService
{
    private CaregiverDetailDto Detail() => new(
        currentUser.UserId, "Test Caregiver", "", 0, "Dhaka", null, "Asia/Dhaka",
        VerificationStatus.NotSubmitted, 0m, 0, [], [], null);

    public Task<PagedResult<CaregiverSummaryDto>> SearchAsync(CaregiverSearchQuery q, CancellationToken ct) =>
        Task.FromResult(new PagedResult<CaregiverSummaryDto>([], q.Page, q.PageSize, 0));
    public Task<CaregiverDetailDto> GetPublicAsync(Guid id, CancellationToken ct) => Task.FromResult(Detail());
    public Task<CaregiverDetailDto> GetMineAsync(CancellationToken ct) => Task.FromResult(Detail());
    public Task<CaregiverDetailDto> UpdateMineAsync(UpdateCaregiverProfileRequest r, CancellationToken ct) => Task.FromResult(Detail());
    public Task<CaregiverDetailDto> SetServicesAsync(SetServicesRequest r, CancellationToken ct) => Task.FromResult(Detail());
    public Task<CaregiverDetailDto> SetAvailabilityAsync(SetAvailabilityRequest r, CancellationToken ct) => Task.FromResult(Detail());
    public Task<CaregiverDetailDto> SubmitForVerificationAsync(CancellationToken ct) => Task.FromResult(Detail());
}
