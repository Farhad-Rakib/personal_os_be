using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Notifications.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Notifications;

public sealed class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly INotificationPusher _notificationPusher;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(
        INotificationRepository notificationRepository,
        INotificationPusher notificationPusher,
        IUnitOfWork unitOfWork)
    {
        _notificationRepository = notificationRepository;
        _notificationPusher = notificationPusher;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(long userId, CancellationToken cancellationToken = default)
    {
        var notifications = await _notificationRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return notifications.Select(ToDto).ToList();
    }

    public async Task MarkAsReadAsync(long userId, long notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await GetOwnedAsync(userId, notificationId, cancellationToken);
        notification.MarkAsRead();

        _notificationRepository.Update(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<NotificationDto> CreateNotificationAsync(
        long userId,
        string type,
        string message,
        string? sourceType = null,
        long? sourceId = null,
        string? linkPath = null,
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification(userId, type, message);
        notification.SetSource(sourceType, sourceId, linkPath);

        await _notificationRepository.AddAsync(notification, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = ToDto(notification);
        await _notificationPusher.PushAsync(userId, dto, cancellationToken);

        return dto;
    }

    public async Task DeleteNotificationAsync(long userId, long notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await GetOwnedAsync(userId, notificationId, cancellationToken);

        _notificationRepository.Delete(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Notification> GetOwnedAsync(long userId, long notificationId, CancellationToken cancellationToken)
    {
        return await _notificationRepository.GetByIdForUserAsync(notificationId, userId, cancellationToken)
            ?? throw new NotificationNotFoundException();
    }

    private static NotificationDto ToDto(Notification notification) => new(
        notification.Id,
        notification.Type,
        notification.Message,
        notification.IsRead,
        notification.CreatedAt,
        notification.SourceType,
        notification.SourceId,
        notification.LinkPath);
}
