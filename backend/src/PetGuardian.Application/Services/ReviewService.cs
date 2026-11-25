using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Reviews;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;
using PetGuardian.Domain.Reviews;

namespace PetGuardian.Application.Services;

public sealed class ReviewService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IValidator<CreateReviewRequest> createValidator,
    IValidator<ReviewListQuery> listValidator,
    IValidator<ReviewHighlightsQuery> highlightsValidator) : IReviewService
{
    private static readonly Expression<Func<Review, ReviewDto>> ToDto = r => new ReviewDto(
        r.Id, r.BookingId,
        r.ReviewerId, r.Reviewer.FullName, r.Reviewer.Role,
        r.RevieweeId, r.Reviewee.FullName,
        r.Rating, r.Comment, r.CreatedAt);

    public async Task<ReviewDto> CreateAsync(Guid bookingId, CreateReviewRequest request, CancellationToken ct)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);
        var me = currentUser.UserId;

        // Only the owner or caregiver of THIS booking. Anyone else gets 404.
        var booking = await db.Bookings.AsNoTracking()
            .Where(b => b.Id == bookingId && (b.OwnerId == me || b.CaregiverId == me))
            .Select(b => new { b.OwnerId, b.CaregiverId, b.Status, b.CompletedAt, OwnerName = b.Owner.FullName, CaregiverName = b.Caregiver.Profile.FullName })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.Status != BookingStatus.Completed)
            throw new BusinessRuleException("You can only review a completed booking.");
        if (!ReviewRules.CanReview(booking.Status, booking.CompletedAt, DateTimeOffset.UtcNow))
            throw new BusinessRuleException("The review period for this booking (30 days) has ended.");

        if (await db.Reviews.AnyAsync(r => r.BookingId == bookingId && r.ReviewerId == me, ct))
            throw new ConflictException("You have already reviewed this booking.");

        // Two-way: the owner rates the caregiver, the caregiver rates the owner.
        var iAmOwner = booking.OwnerId == me;
        var revieweeId = iAmOwner ? booking.CaregiverId : booking.OwnerId;
        var myName = iAmOwner ? booking.OwnerName : booking.CaregiverName;

        var review = new Review
        {
            BookingId = bookingId,
            ReviewerId = me,
            RevieweeId = revieweeId,
            Rating = (short)request.Rating,
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim()
        };
        db.Reviews.Add(review);
        db.Notifications.Add(new Notification
        {
            RecipientId = revieweeId,
            Type = NotificationType.NewReview,
            Title = "New review",
            Body = $"{myName} gave you {request.Rating} star{(request.Rating == 1 ? "" : "s")}.",
            BookingId = bookingId
        });

        // A simultaneous duplicate hits the unique index; AppDbContext turns it into 409.
        await db.SaveChangesAsync(ct);
        await RecalculateRatingAsync(revieweeId, ct);

        return await db.Reviews.AsNoTracking().Where(r => r.Id == review.Id).Select(ToDto).FirstAsync(ct);
    }

    public async Task<IReadOnlyList<ReviewDto>> ListForBookingAsync(Guid bookingId, CancellationToken ct)
    {
        var me = currentUser.UserId;
        var isParticipant = await db.Bookings.AnyAsync(
            b => b.Id == bookingId && (b.OwnerId == me || b.CaregiverId == me), ct);
        if (!isParticipant)
            throw new NotFoundException("Booking not found.");

        // Hidden reviews are only shown to the person who wrote them.
        return await db.Reviews.AsNoTracking()
            .Where(r => r.BookingId == bookingId && (!r.IsHidden || r.ReviewerId == me))
            .OrderBy(r => r.CreatedAt)
            .Select(ToDto)
            .ToListAsync(ct);
    }

    public async Task<PagedResult<ReviewDto>> ListForUserAsync(Guid userId, ReviewListQuery query, CancellationToken ct)
    {
        await listValidator.ValidateAndThrowAsync(query, ct);

        var exists = await db.Profiles.AnyAsync(p => p.Id == userId && p.Role != null, ct);
        if (!exists)
            throw new NotFoundException("User not found.");

        var reviews = db.Reviews.AsNoTracking().Where(r => r.RevieweeId == userId && !r.IsHidden);
        var total = await reviews.CountAsync(ct);
        var items = await reviews
            .OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(ToDto)
            .ToListAsync(ct);

        return new PagedResult<ReviewDto>(items, query.Page, query.PageSize, total);
    }

    public async Task<ReviewHighlightsDto> GetHighlightsAsync(ReviewHighlightsQuery query, CancellationToken ct)
    {
        await highlightsValidator.ValidateAndThrowAsync(query, ct);

        // Only visible reviews between active (not suspended) users, with a real comment.
        var rows = await db.Reviews.AsNoTracking()
            .Where(r => !r.IsHidden
                        && r.Rating >= 4
                        && r.Comment != null && r.Comment.Length >= 15
                        && r.Reviewer.IsActive && r.Reviewee.IsActive)
            .OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id)
            .Take(query.Limit)
            .Select(r => new
            {
                r.Id,
                ReviewerName = r.Reviewer.FullName,
                ReviewerRole = r.Reviewer.Role,
                RevieweeName = r.Reviewee.FullName,
                RevieweeRole = r.Reviewee.Role,
                r.Booking.ServiceType,
                r.Rating,
                r.Comment,
                r.CreatedAt
            })
            .ToListAsync(ct);

        var items = rows.Select(r => new FeaturedReviewDto(
            r.Id, ShortName(r.ReviewerName), r.ReviewerRole,
            ShortName(r.RevieweeName), r.RevieweeRole,
            r.ServiceType, r.Rating, r.Comment!, r.CreatedAt)).ToList();

        // Totals cover every visible review (not only the good ones shown above).
        var visible = db.Reviews.Where(r => !r.IsHidden);
        var total = await visible.CountAsync(ct);
        var average = total == 0 ? 0m : await visible.AverageAsync(r => (decimal)r.Rating, ct);
        var caregivers = await db.CaregiverProfiles.CountAsync(
            c => c.VerificationStatus == VerificationStatus.Approved && c.Profile.IsActive, ct);

        return new ReviewHighlightsDto(items, total, Math.Round(average, 1, MidpointRounding.AwayFromZero), caregivers);
    }

    /// <summary>"Karim Hossain" becomes "Karim H." so full names are not published.</summary>
    public static string ShortName(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "PetGuardian user",
            1 => parts[0],
            _ => $"{parts[0]} {char.ToUpperInvariant(parts[^1][0])}."
        };
    }

    public async Task RecalculateRatingAsync(Guid userId, CancellationToken ct)
    {
        var visible = db.Reviews.Where(r => r.RevieweeId == userId && !r.IsHidden);
        var count = await visible.CountAsync(ct);
        var average = count == 0 ? 0m : await visible.AverageAsync(r => (decimal)r.Rating, ct);

        var profile = await db.Profiles.FirstAsync(p => p.Id == userId, ct);
        profile.ReviewCount = count;
        profile.AverageRating = Math.Round(average, 2, MidpointRounding.AwayFromZero);
        await db.SaveChangesAsync(ct);
    }
}
