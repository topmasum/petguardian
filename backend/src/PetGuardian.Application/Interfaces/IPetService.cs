using PetGuardian.Application.DTOs.Pets;

namespace PetGuardian.Application.Interfaces;

public interface IPetService
{
    Task<IReadOnlyList<PetDto>> GetMyPetsAsync(CancellationToken cancellationToken);
    Task<PetDto> GetMyPetAsync(Guid id, CancellationToken cancellationToken);
    Task<PetDto> CreateAsync(PetRequest request, CancellationToken cancellationToken);
    Task<PetDto> UpdateAsync(Guid id, PetRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
