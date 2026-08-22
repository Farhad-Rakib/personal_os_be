using Perdios.Application.Notifications.Dtos;

namespace Perdios.Application.Common.Interfaces;

/// <summary>
/// Server-initiated push of a newly created notification to the owning
/// user's live SignalR connection(s), if any. Implemented in the Api
/// layer (it needs the SignalR hub context), consumed here so
/// NotificationService doesn't take a dependency on ASP.NET Core SignalR.
/// A user with no open connection is a no-op, not an error — the
/// notification still exists and is picked up on next GET /Notifications.
/// </summary>
public interface INotificationPusher
{
    Task PushAsync(long userId, NotificationDto notification, CancellationToken cancellationToken = default);
}
