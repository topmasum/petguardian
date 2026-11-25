using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reviews;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.IntegrationTests.Infrastructure;

public sealed class FakeReviewService : IReviewService
{
    private static ReviewDto Sample(Guid bookingId) => new(
        Guid.NewGuid(), bookingId, TestUsers.Owner, "Owner", UserRole.Owner,
        TestUsers.Caregiver, "Caregiver", 5, "Great!", DateTimeOffset.UtcNow);

    public Task<ReviewDto> CreateAsync(Guid bookingId, CreateReviewRequest request, CancellationToken ct) => Task.FromResult(Sample(bookingId));
    public Task<IReadOnlyList<ReviewDto>> ListForBookingAsync(Guid bookingId, CancellationToken ct) => Task.FromResult<IReadOnlyList<ReviewDto>>([Sample(bookingId)]);
    public Task<PagedResult<ReviewDto>> ListForUserAsync(Guid userId, ReviewListQuery query, CancellationToken ct) => Task.FromResult(new PagedResult<ReviewDto>([], query.Page, query.PageSize, 0));
    public Task<ReviewHighlightsDto> GetHighlightsAsync(ReviewHighlightsQuery query, CancellationToken ct) =>
        Task.FromResult(new ReviewHighlightsDto([], 0, 0m, 0));
    public Task RecalculateRatingAsync(Guid userId, CancellationToken ct) => Task.CompletedTask;
}
