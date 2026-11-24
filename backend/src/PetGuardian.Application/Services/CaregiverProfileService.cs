using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Caregivers;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Services;

public sealed class CaregiverProfileService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IValidator<CaregiverSearchQuery> searchValidator,
    IValidator<UpdateCaregiverProfileRequest> updateValidator,
    IValidator<SetServicesRequest> servicesValidator,
    IValidator<SetAvailabilityRequest> availabilityValidator) : ICaregiverProfileService
{
    /// <summary>What owners may see: approved, active caregivers only.</summary>
    private IQueryable<CaregiverProfile> VisibleCaregivers() =>
        db.CaregiverProfiles.Where(c =>
            c.VerificationStatus == VerificationStatus.Approved &&
            c.Profile.IsActive &&
            c.Profile.Role == UserRole.Caregiver);

    public async Task<PagedResult<CaregiverSummaryDto>> SearchAsync(CaregiverSearchQuery q, CancellationToken ct)
    {
        await searchValidator.ValidateAndThrowAsync(q, ct);

        var query = VisibleCaregivers().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.City))
        {
            var city = q.City.Trim().ToLower();
            query = query.Where(c => c.City.ToLower() == city);
        }

        if (!string.IsNullOrWhiteSpace(q.Area))
        {
            var area = q.Area.Trim().ToLower();
            query = query.Where(c => c.Area != null && c.Area.ToLower().Contains(area));
        }

        if (q.MinRating is { } minRating)
        {
            query = query.Where(c => c.Profile.AverageRating >= minRating);
        }

        var service = q.Service;
        var minPrice = q.MinPrice;
        var maxPrice = q.MaxPrice;

        // A caregiver matches if at least ONE active service fits all service/price filters.
        if (service is not null || minPrice is not null || maxPrice is not null)
        {
            query = query.Where(c => c.Services.Any(s =>
                s.IsActive &&
                (service == null || s.ServiceType == service) &&
                (minPrice == null || s.Price >= minPrice) &&
                (maxPrice == null || s.Price <= maxPrice)));
        }

        var total = await query.CountAsync(ct);

        var ordered = (q.Sort ?? "rating").ToLowerInvariant() switch
        {
            "price" => query.OrderBy(c => c.Services
                .Where(s => s.IsActive && (service == null || s.ServiceType == service))
                .Min(s => (decimal?)s.Price)),
            "experience" => query.OrderByDescending(c => c.YearsOfExperience),
            _ => query.OrderByDescending(c => c.Profile.AverageRating)
                      .ThenByDescending(c => c.Profile.ReviewCount)
        };

        var items = await ordered
            .ThenBy(c => c.Id)                       // stable order across pages
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(c => new CaregiverSummaryDto(
                c.Id,
                c.Profile.FullName,
                c.City,
                c.Area,
                c.YearsOfExperience,
                c.Profile.AverageRating,
                c.Profile.ReviewCount,
                c.Services.Where(s => s.IsActive && (service == null || s.ServiceType == service))
                          .Min(s => (decimal?)s.Price),
                c.Services.Where(s => s.IsActive).Select(s => s.ServiceType).ToList(),
                c.Profile.AvatarPath))
            .ToListAsync(ct);

        return new PagedResult<CaregiverSummaryDto>(items, q.Page, q.PageSize, total);
    }

    public async Task<CaregiverDetailDto> GetPublicAsync(Guid id, CancellationToken ct) =>
        await ProjectDetailAsync(VisibleCaregivers().Where(c => c.Id == id), ct)
        ?? throw new NotFoundException("Caregiver not found.");

    public async Task<CaregiverDetailDto> GetMineAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId;
        return await ProjectDetailAsync(db.CaregiverProfiles.Where(c => c.Id == userId), ct)
               ?? throw new NotFoundException("Caregiver profile not found.");
    }

    public async Task<CaregiverDetailDto> UpdateMineAsync(UpdateCaregiverProfileRequest r, CancellationToken ct)
    {
        await updateValidator.ValidateAndThrowAsync(r, ct);

        var caregiver = await LoadMineAsync(ct);
        caregiver.Bio = r.Bio.Trim();
        caregiver.YearsOfExperience = r.YearsOfExperience;
        caregiver.City = r.City.Trim();
        caregiver.Area = string.IsNullOrWhiteSpace(r.Area) ? null : r.Area.Trim();

        await db.SaveChangesAsync(ct);
        return await GetMineAsync(ct);
    }

    public async Task<CaregiverDetailDto> SetServicesAsync(SetServicesRequest r, CancellationToken ct)
    {
        await servicesValidator.ValidateAndThrowAsync(r, ct);

        var caregiver = await LoadMineAsync(ct);
        var existing = await db.CaregiverServices.Where(s => s.CaregiverId == caregiver.Id).ToListAsync(ct);

        foreach (var item in r.Services)
        {
            var type = item.ServiceType!.Value;
            var service = existing.FirstOrDefault(s => s.ServiceType == type);
            if (service is null)
            {
                service = new CaregiverService { CaregiverId = caregiver.Id, ServiceType = type };
                db.CaregiverServices.Add(service);
            }

            service.Price = item.Price;
            service.PriceUnit = item.PriceUnit!.Value;
            service.Description = string.IsNullOrWhiteSpace(item.Description) ? null : item.Description.Trim();
            service.IsActive = true;
        }

        // Not in the new list -> deactivate (never delete: bookings still reference them).
        var requested = r.Services.Select(s => s.ServiceType!.Value).ToHashSet();
        foreach (var old in existing.Where(s => !requested.Contains(s.ServiceType)))
        {
            old.IsActive = false;
        }

        await db.SaveChangesAsync(ct);
        return await GetMineAsync(ct);
    }

    public async Task<CaregiverDetailDto> SetAvailabilityAsync(SetAvailabilityRequest r, CancellationToken ct)
    {
        await availabilityValidator.ValidateAndThrowAsync(r, ct);

        var caregiver = await LoadMineAsync(ct);
        var existing = await db.CaregiverAvailability.Where(a => a.CaregiverId == caregiver.Id).ToListAsync(ct);
        db.CaregiverAvailability.RemoveRange(existing);

        foreach (var slot in r.Slots)
        {
            db.CaregiverAvailability.Add(new CaregiverAvailability
            {
                CaregiverId = caregiver.Id,
                DayOfWeek = slot.DayOfWeek,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime
            });
        }

        await db.SaveChangesAsync(ct);
        return await GetMineAsync(ct);
    }

    public async Task<CaregiverDetailDto> SubmitForVerificationAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var caregiver = await db.CaregiverProfiles
            .Include(c => c.Services)
            .Include(c => c.Availability)
            .FirstOrDefaultAsync(c => c.Id == userId, ct)
            ?? throw new NotFoundException("Caregiver profile not found.");

        if (caregiver.VerificationStatus == VerificationStatus.Pending)
            throw new ConflictException("Verification is already pending.");
        if (caregiver.VerificationStatus == VerificationStatus.Approved)
            throw new ConflictException("You are already verified.");

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(caregiver.Bio)) missing.Add("a bio");
        if (!caregiver.Services.Any(s => s.IsActive)) missing.Add("at least one service");
        if (caregiver.Availability.Count == 0) missing.Add("a weekly schedule");
        if (missing.Count > 0)
            throw new BusinessRuleException($"Please add {string.Join(", ", missing)} before requesting verification.");

        caregiver.VerificationStatus = VerificationStatus.Pending;
        await db.SaveChangesAsync(ct);
        return await GetMineAsync(ct);
    }

    private async Task<CaregiverProfile> LoadMineAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId;
        return await db.CaregiverProfiles.FirstOrDefaultAsync(c => c.Id == userId, ct)
               ?? throw new NotFoundException("Caregiver profile not found.");
    }

    private static async Task<CaregiverDetailDto?> ProjectDetailAsync(
        IQueryable<CaregiverProfile> source, CancellationToken ct)
    {
        var d = await source.AsNoTracking().Select(c => new
        {
            c.Id, c.Profile.FullName, c.Bio, c.YearsOfExperience, c.City, c.Area, c.TimeZone,
            c.VerificationStatus, c.Profile.AverageRating, c.Profile.ReviewCount, c.Profile.AvatarPath,
            Services = c.Services.Where(s => s.IsActive)
                .Select(s => new CaregiverServiceDto(s.Id, s.ServiceType, s.Price, s.PriceUnit, s.Description))
                .ToList(),
            Slots = c.Availability
                .Select(a => new AvailabilitySlotDto(a.DayOfWeek, a.StartTime, a.EndTime))
                .ToList()
        }).FirstOrDefaultAsync(ct);

        if (d is null) return null;

        // Day names are stored as text, so sort Sunday..Saturday in memory.
        return new CaregiverDetailDto(
            d.Id, d.FullName, d.Bio, d.YearsOfExperience, d.City, d.Area, d.TimeZone,
            d.VerificationStatus, d.AverageRating, d.ReviewCount,
            d.Services.OrderBy(s => s.ServiceType).ToList(),
            d.Slots.OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime).ToList(),
            d.AvatarPath);
    }
}
