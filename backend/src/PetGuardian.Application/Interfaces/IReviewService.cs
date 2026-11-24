using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reviews;

namespace PetGuardian.Application.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> CreateAsync(Guid bookingId, CreateReviewRequest request, CancellationToken ct);
    Task<IReadOnlyList<ReviewDto>> ListForBookingAsync(Guid bookingId, CancellationToken ct);
    Task<PagedResult<ReviewDto>> ListForUserAsync(Guid userId, ReviewListQuery query, CancellationToken ct);

    /// <summary>Recomputes a user's average rating and review count from their visible reviews.
    /// Also used later by admin moderation (hide/unhide).</summary>
    Task RecalculateRatingAsync(Guid userId, CancellationToken ct);
}
