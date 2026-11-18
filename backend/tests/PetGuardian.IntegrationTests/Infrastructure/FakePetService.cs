using PetGuardian.Application.DTOs.Pets;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.IntegrationTests.Infrastructure;

/// <summary>Lets pet authorization be tested without a database.</summary>
public sealed class FakePetService : IPetService
{
    public Task<IReadOnlyList<PetDto>> GetMyPetsAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<PetDto>>([]);
    public Task<PetDto> GetMyPetAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
    public Task<PetDto> CreateAsync(PetRequest r, CancellationToken ct) => throw new NotSupportedException();
    public Task<PetDto> UpdateAsync(Guid id, PetRequest r, CancellationToken ct) => throw new NotSupportedException();
    public Task DeleteAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
}
