using PetGuardian.Application.DTOs.Common;
using PetGuardian.Application.DTOs.Notifications;

namespace PetGuardian.Application.Interfaces;

public interface INotificationService
{
    Task<PagedResult<NotificationDto>> ListMineAsync(NotificationListQuery query, CancellationToken ct);
    Task<UnreadCountDto> UnreadCountAsync(CancellationToken ct);
    Task MarkReadAsync(Guid id, CancellationToken ct);
    Task MarkAllReadAsync(CancellationToken ct);
}
