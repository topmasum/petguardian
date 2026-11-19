using PetGuardian.Application.DTOs.Bookings;
using PetGuardian.Application.DTOs.Common;

namespace PetGuardian.Application.Interfaces;

public interface IBookingService
{
    Task<BookingDetailDto> CreateAsync(CreateBookingRequest request, CancellationToken ct);
    Task<PagedResult<BookingSummaryDto>> ListMineAsync(BookingListQuery query, CancellationToken ct);
    Task<BookingDetailDto> GetAsync(Guid id, CancellationToken ct);
    Task<BookingDetailDto> AcceptAsync(Guid id, CancellationToken ct);
    Task<BookingDetailDto> RejectAsync(Guid id, string? reason, CancellationToken ct);
    Task<BookingDetailDto> StartAsync(Guid id, CancellationToken ct);
    Task<BookingDetailDto> CompleteAsync(Guid id, CancellationToken ct);
    Task<BookingDetailDto> CancelAsync(Guid id, string? reason, CancellationToken ct);
}
