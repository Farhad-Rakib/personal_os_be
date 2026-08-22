using Microsoft.AspNetCore.SignalR;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Notifications.Dtos;

namespace Perdios.Api.Hubs;

/// <summary>
/// Lives in Api (not Infrastructure) because it needs
/// IHubContext&lt;NotificationHub&gt;, and NotificationHub is itself an
/// Api-hosted type — same reasoning as DistributedPermissionCache/
/// DistributedAppCache under Api/Startup. Registered directly in
/// Program.cs, not via AddInfrastructure/AddPersistence.
/// </summary>
public sealed class SignalRNotificationPusher : INotificationPusher
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRNotificationPusher(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task PushAsync(long userId, NotificationDto notification, CancellationToken cancellationToken = default)
    {
        return _hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveNotification", notification, cancellationToken);
    }
}
