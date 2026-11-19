using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Enums;

namespace PetGuardian.IntegrationTests.Infrastructure;

public sealed class FakeBookingService : IBookingService
{
    private static BookingDetailDto Detail(Guid id, BookingStatus status) => new(
        id, status, ServiceType.DogWalking, 300m, PriceUnit.PerHour, 600m,
        DateTimeOffset.UtcNow.AddDays(1), DateTimeOffset.UtcNow.AddDays(1).AddHours(2),
        TestUsers.Owner, "Owner", TestUsers.Caregiver, "Caregiver",
        null, null, null, null, null, null, [], [], DateTimeOffset.UtcNow);

    public Task<BookingDetailDto> CreateAsync(CreateBookingRequest r, CancellationToken ct) => Task.FromResult(Detail(Guid.NewGuid(), BookingStatus.Pending));
    public Task<PagedResult<BookingSummaryDto>> ListMineAsync(BookingListQuery q, CancellationToken ct) => Task.FromResult(new PagedResult<BookingSummaryDto>([], q.Page, q.PageSize, 0));
    public Task<BookingDetailDto> GetAsync(Guid id, CancellationToken ct) => Task.FromResult(Detail(id, BookingStatus.Pending));
    public Task<BookingDetailDto> AcceptAsync(Guid id, CancellationToken ct) => Task.FromResult(Detail(id, BookingStatus.Accepted));
    public Task<BookingDetailDto> RejectAsync(Guid id, string? reason, CancellationToken ct) => Task.FromResult(Detail(id, BookingStatus.Rejected));
    public Task<BookingDetailDto> StartAsync(Guid id, CancellationToken ct) => Task.FromResult(Detail(id, BookingStatus.InProgress));
    public Task<BookingDetailDto> CompleteAsync(Guid id, CancellationToken ct) => Task.FromResult(Detail(id, BookingStatus.Completed));
    public Task<BookingDetailDto> CancelAsync(Guid id, string? reason, CancellationToken ct) => Task.FromResult(Detail(id, BookingStatus.Cancelled));
}
