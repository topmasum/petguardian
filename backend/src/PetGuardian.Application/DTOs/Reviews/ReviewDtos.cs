using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Reviews;

public sealed record CreateReviewRequest(int Rating, string? Comment);

public sealed class ReviewListQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed record ReviewDto(
    Guid Id,
    Guid BookingId,
    Guid ReviewerId,
    string ReviewerName,
    UserRole? ReviewerRole,
    Guid RevieweeId,
    string RevieweeName,
    int Rating,
    string? Comment,
    DateTimeOffset CreatedAt);

/// <summary>Query for the public home-page reviews.</summary>
public sealed class ReviewHighlightsQuery
{
    public int Limit { get; set; } = 6;
}

/// <summary>A real review shown on the public home page. Names are shortened to "First L." for privacy.</summary>
public sealed record FeaturedReviewDto(
    Guid Id,
    string ReviewerName,
    UserRole? ReviewerRole,
    string RevieweeName,
    UserRole? RevieweeRole,
    ServiceType ServiceType,
    int Rating,
    string Comment,
    DateTimeOffset CreatedAt);

/// <summary>Home-page trust section: recent good reviews plus totals over ALL visible reviews.</summary>
public sealed record ReviewHighlightsDto(
    IReadOnlyList<FeaturedReviewDto> Items,
    int TotalReviews,
    decimal AverageRating,
    int VerifiedCaregivers);
