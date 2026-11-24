using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Profiles;
using PetGuardian.Application.Interfaces;
using PetGuardian.Application.Mappings;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Services;

public sealed class ProfileService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IUserAccessProvider accessProvider,
    IValidator<OnboardingRequest> onboardingValidator,
    IValidator<UpdateProfileRequest> updateValidator) : IProfileService
{
    public async Task<ProfileDto> GetMyProfileAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        return await db.Profiles
            .AsNoTracking()
            .Where(p => p.Id == userId)
            .Select(p => new ProfileDto(
                p.Id, p.Email, p.FullName, p.Role, p.Role != null,
                p.PhoneNumber, p.City, p.Area, p.IsActive,
                p.AverageRating, p.ReviewCount, p.CreatedAt, p.AvatarPath))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Profile not found.");
    }

    public async Task<ProfileDto> CompleteOnboardingAsync(
        OnboardingRequest request, CancellationToken cancellationToken)
    {
        // 1. Validate input -> 400 with field errors if invalid.
        await onboardingValidator.ValidateAndThrowAsync(request, cancellationToken);

        // 2. Load the caller's own profile (id from the token, never from the body).
        var profile = await LoadMyProfileAsync(cancellationToken);

        // 3. Business rule: the role can only be chosen once.
        if (profile.Role is not null)
        {
            throw new ConflictException("Onboarding has already been completed.");
        }

        profile.Role = request.Role;
        ApplyContactDetails(profile, request.FullName, request.PhoneNumber, request.City, request.Area);

        // 4. Caregivers get an empty caregiver profile, saved in the SAME transaction.
        if (request.Role == UserRole.Caregiver)
        {
            db.CaregiverProfiles.Add(new CaregiverProfile
            {
                Id = profile.Id,
                City = profile.City!,
                Area = profile.Area,
                VerificationStatus = VerificationStatus.NotSubmitted
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        // 5. The role changed: clear the 30s cache so it applies immediately.
        accessProvider.Invalidate(profile.Id);

        return profile.ToDto();
    }

    public async Task<ProfileDto> UpdateMyProfileAsync(
        UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var profile = await LoadMyProfileAsync(cancellationToken);
        ApplyContactDetails(profile, request.FullName, request.PhoneNumber, request.City, request.Area);

        await db.SaveChangesAsync(cancellationToken);
        return profile.ToDto();
    }

    private async Task<Profile> LoadMyProfileAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        return await db.Profiles.FirstOrDefaultAsync(p => p.Id == userId, cancellationToken)
               ?? throw new NotFoundException("Profile not found.");
    }

    /// <summary>Trims text and turns empty optional fields into null.</summary>
    private static void ApplyContactDetails(
        Profile profile, string fullName, string? phone, string? city, string? area)
    {
        profile.FullName = fullName.Trim();
        profile.PhoneNumber = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        profile.City = string.IsNullOrWhiteSpace(city) ? null : city.Trim();
        profile.Area = string.IsNullOrWhiteSpace(area) ? null : area.Trim();
    }
}
