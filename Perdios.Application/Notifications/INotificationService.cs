using Perdios.Application.Notifications.Dtos;

namespace Perdios.Application.Notifications;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(long userId, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(long userId, long notificationId, CancellationToken cancellationToken = default);
    Task<NotificationDto> CreateNotificationAsync(
        long userId,
        string type,
        string message,
        string? sourceType = null,
        long? sourceId = null,
        string? linkPath = null,
        CancellationToken cancellationToken = default);
    Task DeleteNotificationAsync(long userId, long notificationId, CancellationToken cancellationToken = default);
}
