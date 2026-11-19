using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.DTOs.Bookings;

public sealed record CreateBookingRequest(
    Guid CaregiverId,
    Guid ServiceId,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    IReadOnlyList<Guid> PetIds,
    string? Notes);

public sealed record ReasonRequest(string? Reason);

public sealed class BookingListQuery
{
    public BookingStatus? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed record BookingPetDto(Guid Id, string Name, PetSpecies Species);

public sealed record BookingHistoryDto(
    BookingStatus? FromStatus, BookingStatus ToStatus, Guid? ChangedById, string? Reason, DateTimeOffset At);

public sealed record BookingSummaryDto(
    Guid Id,
    BookingStatus Status,
    ServiceType ServiceType,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    decimal TotalAmount,
    Guid OwnerId,
    string OwnerName,
    Guid CaregiverId,
    string CaregiverName,
    IReadOnlyList<string> PetNames,
    DateTimeOffset CreatedAt);

public sealed record BookingDetailDto(
    Guid Id,
    BookingStatus Status,
    ServiceType ServiceType,
    decimal UnitPrice,
    PriceUnit PriceUnit,
    decimal TotalAmount,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    Guid OwnerId,
    string OwnerName,
    Guid CaregiverId,
    string CaregiverName,
    string? OwnerNotes,
    string? CancellationReason,
    DateTimeOffset? RespondedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? CancelledAt,
    IReadOnlyList<BookingPetDto> Pets,
    IReadOnlyList<BookingHistoryDto> History,
    DateTimeOffset CreatedAt);
