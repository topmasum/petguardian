using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Bookings;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Services;

public sealed class BookingService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IValidator<CreateBookingRequest> createValidator,
    IValidator<BookingListQuery> listValidator) : IBookingService
{
    // ------------------------------------------------------------------ create
    public async Task<BookingDetailDto> CreateAsync(CreateBookingRequest r, CancellationToken ct)
    {
        await createValidator.ValidateAndThrowAsync(r, ct);

        var ownerId = currentUser.UserId;
        var start = r.StartsAt.ToUniversalTime();   // PostgreSQL timestamptz needs UTC
        var end = r.EndsAt.ToUniversalTime();

        // 1. Caregiver must be bookable (approved + active).
        var caregiver = await db.CaregiverProfiles.AsNoTracking()
            .Where(c => c.Id == r.CaregiverId
                        && c.VerificationStatus == VerificationStatus.Approved
                        && c.Profile.IsActive
                        && c.Profile.Role == UserRole.Caregiver)
            .Select(c => new
            {
                c.Id,
                c.TimeZone,
                Slots = c.Availability.Select(a => new WeeklySlot(a.DayOfWeek, a.StartTime, a.EndTime)).ToList()
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Caregiver not found.");

        if (caregiver.Id == ownerId)
            throw new BusinessRuleException("You cannot book yourself.");

        // 2. Service must belong to that caregiver and be active.
        var service = await db.CaregiverServices.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == r.ServiceId && s.CaregiverId == caregiver.Id && s.IsActive, ct)
            ?? throw new NotFoundException("Service not found for this caregiver.");

        // 3. Every pet must be mine and not deleted.
        var petIds = r.PetIds.Distinct().ToList();
        var myPets = await db.Pets.CountAsync(p => petIds.Contains(p.Id) && p.OwnerId == ownerId && p.DeletedAt == null, ct);
        if (myPets != petIds.Count)
            throw new BusinessRuleException("One or more pets were not found.");

        // 4. Must fit the caregiver's weekly schedule, in THEIR time zone.
        var tz = TimeZoneInfo.FindSystemTimeZoneById(caregiver.TimeZone);
        var localStart = TimeZoneInfo.ConvertTime(start, tz).DateTime;
        var localEnd = TimeZoneInfo.ConvertTime(end, tz).DateTime;
        if (!AvailabilityRules.FitsSchedule(service.PriceUnit, localStart, localEnd, caregiver.Slots))
            throw new BusinessRuleException("The requested time is outside the caregiver's working hours.");

        // 5. Not during time off.
        var onTimeOff = await db.CaregiverTimeOff.AnyAsync(
            t => t.CaregiverId == caregiver.Id && t.StartsAt < end && t.EndsAt > start, ct);
        if (onTimeOff)
            throw new BusinessRuleException("The caregiver is not available at that time.");

        // 6. Build the booking with a price SNAPSHOT.
        var booking = new Booking
        {
            OwnerId = ownerId,
            CaregiverId = caregiver.Id,
            ServiceId = service.Id,
            ServiceType = service.ServiceType,
            UnitPrice = service.Price,
            PriceUnit = service.PriceUnit,
            TotalAmount = BookingPricing.Total(service.PriceUnit, service.Price, start, end),
            StartsAt = start,
            EndsAt = end,
            Status = BookingStatus.Pending,
            OwnerNotes = Clean(r.Notes)
        };
        foreach (var petId in petIds)
        {
            booking.BookingPets.Add(new BookingPet { PetId = petId });
        }
        booking.StatusHistory.Add(new BookingStatusHistory { ToStatus = BookingStatus.Pending, ChangedById = ownerId });

        db.Bookings.Add(booking);
        Notify(caregiver.Id, NotificationType.BookingRequested, "New booking request",
            $"You have a new {service.ServiceType} request.", booking.Id);

        // 7. Save. The database's exclusion constraint makes overlapping bookings impossible;
        //    AppDbContext turns that error into a 409 ConflictException.
        await db.SaveChangesAsync(ct);

        return await GetAsync(booking.Id, ct);
    }

    // ------------------------------------------------------------------ read
    public async Task<PagedResult<BookingSummaryDto>> ListMineAsync(BookingListQuery q, CancellationToken ct)
    {
        await listValidator.ValidateAndThrowAsync(q, ct);

        var userId = currentUser.UserId;
        var query = db.Bookings.AsNoTracking();
        query = currentUser.Role == UserRole.Caregiver
            ? query.Where(b => b.CaregiverId == userId)
            : query.Where(b => b.OwnerId == userId);

        if (q.Status is { } status)
        {
            query = query.Where(b => b.Status == status);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(b => b.StartsAt).ThenBy(b => b.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(b => new BookingSummaryDto(
                b.Id, b.Status, b.ServiceType, b.StartsAt, b.EndsAt, b.TotalAmount,
                b.OwnerId, b.Owner.FullName, b.CaregiverId, b.Caregiver.Profile.FullName,
                b.BookingPets.Select(bp => bp.Pet.Name).ToList(),
                b.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<BookingSummaryDto>(items, q.Page, q.PageSize, total);
    }

    public async Task<BookingDetailDto> GetAsync(Guid id, CancellationToken ct)
    {
        var userId = currentUser.UserId;

        return await db.Bookings.AsNoTracking()
            .Where(b => b.Id == id && (b.OwnerId == userId || b.CaregiverId == userId))
            .Select(b => new BookingDetailDto(
                b.Id, b.Status, b.ServiceType, b.UnitPrice, b.PriceUnit, b.TotalAmount,
                b.StartsAt, b.EndsAt,
                b.OwnerId, b.Owner.FullName, b.CaregiverId, b.Caregiver.Profile.FullName,
                b.OwnerNotes, b.CancellationReason,
                b.RespondedAt, b.StartedAt, b.CompletedAt, b.CancelledAt,
                b.BookingPets.Select(bp => new BookingPetDto(bp.PetId, bp.Pet.Name, bp.Pet.Species)).ToList(),
                b.StatusHistory.OrderBy(h => h.CreatedAt)
                    .Select(h => new BookingHistoryDto(h.FromStatus, h.ToStatus, h.ChangedById, h.Reason, h.CreatedAt))
                    .ToList(),
                b.CreatedAt))
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Booking not found.");
    }

    // ------------------------------------------------------------------ status changes
    public Task<BookingDetailDto> AcceptAsync(Guid id, CancellationToken ct) =>
        TransitionAsync(id, BookingStatus.Accepted, null, ct);

    public Task<BookingDetailDto> RejectAsync(Guid id, string? reason, CancellationToken ct) =>
        TransitionAsync(id, BookingStatus.Rejected, reason, ct);

    public Task<BookingDetailDto> StartAsync(Guid id, CancellationToken ct) =>
        TransitionAsync(id, BookingStatus.InProgress, null, ct);

    public Task<BookingDetailDto> CompleteAsync(Guid id, CancellationToken ct) =>
        TransitionAsync(id, BookingStatus.Completed, null, ct);

    public Task<BookingDetailDto> CancelAsync(Guid id, string? reason, CancellationToken ct) =>
        TransitionAsync(id, BookingStatus.Cancelled, reason, ct);

    private async Task<BookingDetailDto> TransitionAsync(Guid id, BookingStatus to, string? reason, CancellationToken ct)
    {
        if (reason is { Length: > 500 })
            throw new ValidationException([new ValidationFailure("Reason", "Reason must be 500 characters or fewer.")]);

        var userId = currentUser.UserId;
        var booking = await db.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && (b.OwnerId == userId || b.CaregiverId == userId), ct)
            ?? throw new NotFoundException("Booking not found.");

        var isCaregiver = booking.CaregiverId == userId;
        var now = DateTimeOffset.UtcNow;

        // Who may do what.
        var allowed = to switch
        {
            BookingStatus.Accepted or BookingStatus.Rejected or BookingStatus.InProgress or BookingStatus.Completed => isCaregiver,
            // A caregiver answers a PENDING request with reject, not cancel.
            BookingStatus.Cancelled => !(isCaregiver && booking.Status == BookingStatus.Pending),
            _ => false
        };
        if (!allowed)
            throw new ForbiddenException("You cannot perform this action on this booking.");

        if (!BookingStateMachine.CanTransition(booking.Status, to))
            throw new ConflictException($"A {booking.Status} booking cannot be changed to {to}.");

        // Time rules.
        switch (to)
        {
            case BookingStatus.Accepted or BookingStatus.Rejected or BookingStatus.Cancelled when now >= booking.StartsAt:
                throw new BusinessRuleException("This booking's start time has already passed.");
            case BookingStatus.InProgress when now < booking.StartsAt.AddMinutes(-30) || now > booking.EndsAt:
                throw new BusinessRuleException("A booking can be started from 30 minutes before its start time until its end time.");
        }

        var from = booking.Status;
        booking.Status = to;

        switch (to)
        {
            case BookingStatus.Accepted or BookingStatus.Rejected:
                booking.RespondedAt = now;
                break;
            case BookingStatus.InProgress:
                booking.StartedAt = now;
                break;
            case BookingStatus.Completed:
                booking.CompletedAt = now;
                break;
            case BookingStatus.Cancelled:
                booking.CancelledAt = now;
                booking.CancelledById = userId;
                booking.CancellationReason = Clean(reason);
                break;
        }

        db.BookingStatusHistory.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            FromStatus = from,
            ToStatus = to,
            ChangedById = userId,
            Reason = Clean(reason)
        });

        var recipient = isCaregiver ? booking.OwnerId : booking.CaregiverId;
        var (type, title, body) = to switch
        {
            BookingStatus.Accepted => (NotificationType.BookingAccepted, "Booking accepted", "Your booking request was accepted."),
            BookingStatus.Rejected => (NotificationType.BookingRejected, "Booking declined", "Your booking request was declined."),
            BookingStatus.InProgress => (NotificationType.BookingStarted, "Service started", "The caregiver has started the service."),
            BookingStatus.Completed => (NotificationType.BookingCompleted, "Service completed", "The service is complete. Please leave a review."),
            _ => (NotificationType.BookingCancelled, "Booking cancelled", "A booking was cancelled.")
        };
        Notify(recipient, type, title, body, booking.Id);

        // The xmin concurrency token makes a simultaneous change fail with 409.
        await db.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    private void Notify(Guid recipientId, NotificationType type, string title, string body, Guid bookingId) =>
        db.Notifications.Add(new Notification
        {
            RecipientId = recipientId,
            Type = type,
            Title = title,
            Body = body,
            BookingId = bookingId
        });

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
