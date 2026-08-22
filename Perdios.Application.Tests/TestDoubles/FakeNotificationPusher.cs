using Perdios.Application.Common.Interfaces;
using Perdios.Application.Notifications.Dtos;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeNotificationPusher : INotificationPusher
{
    public List<(long UserId, NotificationDto Notification)> Pushed { get; } = new();

    public Task PushAsync(long userId, NotificationDto notification, CancellationToken cancellationToken = default)
    {
        Pushed.Add((userId, notification));
        return Task.CompletedTask;
    }
}
