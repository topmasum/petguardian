using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Profiles;
using PetGuardian.Application.Interfaces;

namespace PetGuardian.Application.Services;

public sealed class ProfileService(IAppDbContext db, ICurrentUser currentUser) : IProfileService
{
    public async Task<ProfileDto> GetMyProfileAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;   // from the verified token, never from the request

        // Project straight into the DTO: only the needed columns are read.
        return await db.Profiles
            .AsNoTracking()
            .Where(p => p.Id == userId)
            .Select(p => new ProfileDto(
                p.Id, p.Email, p.FullName, p.Role, p.Role != null,
                p.PhoneNumber, p.City, p.Area, p.IsActive,
                p.AverageRating, p.ReviewCount, p.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Profile not found.");
    }
}
