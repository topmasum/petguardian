using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Caregivers;

/// <summary>Query string for GET /api/v1/caregivers.</summary>
public sealed class CaregiverSearchQuery
{
    public ServiceType? Service { get; set; }
    public string? City { get; set; }
    public string? Area { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinRating { get; set; }
    /// <summary>"rating" (default), "price" or "experience".</summary>
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed record CaregiverSummaryDto(
    Guid Id,
    string FullName,
    string City,
    string? Area,
    int YearsOfExperience,
    decimal AverageRating,
    int ReviewCount,
    decimal? LowestPrice,
    IReadOnlyList<ServiceType> Services,
    string? AvatarPath);

public sealed record CaregiverServiceDto(
    Guid Id, ServiceType ServiceType, decimal Price, PriceUnit PriceUnit, string? Description);

public sealed record AvailabilitySlotDto(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);

public sealed record CaregiverDetailDto(
    Guid Id,
    string FullName,
    string Bio,
    int YearsOfExperience,
    string City,
    string? Area,
    string TimeZone,
    VerificationStatus VerificationStatus,
    decimal AverageRating,
    int ReviewCount,
    IReadOnlyList<CaregiverServiceDto> Services,
    IReadOnlyList<AvailabilitySlotDto> Availability,
    string? AvatarPath);

public sealed record UpdateCaregiverProfileRequest(string Bio, int YearsOfExperience, string City, string? Area);

public sealed record ServiceRequest(ServiceType? ServiceType, decimal Price, PriceUnit? PriceUnit, string? Description);

/// <summary>The caregiver's COMPLETE list of services. Anything not listed is deactivated.</summary>
public sealed record SetServicesRequest(IReadOnlyList<ServiceRequest> Services);

/// <summary>The caregiver's COMPLETE weekly schedule. Replaces the old one.</summary>
public sealed record SetAvailabilityRequest(IReadOnlyList<AvailabilitySlotDto> Slots);
