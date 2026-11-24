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
