using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Pets;
using PetGuardian.Application.Interfaces;
using PetGuardian.Application.Mappings;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Services;

public sealed class PetService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IValidator<PetRequest> validator) : IPetService
{
    private const int MaxPetsPerOwner = 20;

    private static readonly BookingStatus[] ActiveStatuses =
        [BookingStatus.Pending, BookingStatus.Accepted, BookingStatus.InProgress];

    /// <summary>
    /// The ONLY way pets are read: always filtered by the caller's id and not deleted.
    /// Someone else's pet is simply "not found", which reveals nothing.
    /// </summary>
    private IQueryable<Pet> MyPets()
    {
        var ownerId = currentUser.UserId;
        return db.Pets.Where(p => p.OwnerId == ownerId && p.DeletedAt == null);
    }

    public async Task<IReadOnlyList<PetDto>> GetMyPetsAsync(CancellationToken cancellationToken) =>
        await MyPets().AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(PetMappings.Projection)
            .ToListAsync(cancellationToken);

    public async Task<PetDto> GetMyPetAsync(Guid id, CancellationToken cancellationToken) =>
        await MyPets().AsNoTracking()
            .Where(p => p.Id == id)
            .Select(PetMappings.Projection)
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException("Pet not found.");

    public async Task<PetDto> CreateAsync(PetRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        if (await MyPets().CountAsync(cancellationToken) >= MaxPetsPerOwner)
        {
            throw new BusinessRuleException($"You can have at most {MaxPetsPerOwner} pets.");
        }

        var pet = new Pet { OwnerId = currentUser.UserId };
        Apply(pet, request);

        db.Pets.Add(pet);
        await db.SaveChangesAsync(cancellationToken);
        return pet.ToDto();
    }

    public async Task<PetDto> UpdateAsync(Guid id, PetRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var pet = await LoadMyPetAsync(id, cancellationToken);
        Apply(pet, request);

        await db.SaveChangesAsync(cancellationToken);
        return pet.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var pet = await LoadMyPetAsync(id, cancellationToken);

        var inActiveBooking = await db.BookingPets.AnyAsync(
            bp => bp.PetId == id && ActiveStatuses.Contains(bp.Booking.Status), cancellationToken);
        if (inActiveBooking)
        {
            throw new ConflictException("This pet is part of an active booking and cannot be deleted.");
        }

        // Soft delete: hidden everywhere, but old bookings keep their history.
        pet.DeletedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<Pet> LoadMyPetAsync(Guid id, CancellationToken cancellationToken) =>
        await MyPets().FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
        ?? throw new NotFoundException("Pet not found.");

    private static void Apply(Pet pet, PetRequest r)
    {
        pet.Name = r.Name.Trim();
        pet.Species = r.Species!.Value;
        pet.Breed = Clean(r.Breed);
        pet.Sex = r.Sex;
        pet.DateOfBirth = r.DateOfBirth;
        pet.WeightKg = r.WeightKg;
        pet.IsVaccinated = r.IsVaccinated;
        pet.MedicalNotes = Clean(r.MedicalNotes);
        pet.BehaviorNotes = Clean(r.BehaviorNotes);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
