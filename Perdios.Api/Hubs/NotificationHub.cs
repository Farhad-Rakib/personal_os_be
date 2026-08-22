using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Perdios.Api.Hubs;

/// <summary>
/// No client-invocable methods — server-to-client push only, via
/// SignalRNotificationPusher's IHubContext&lt;NotificationHub&gt;. A prior
/// version exposed a client-invoked SendNotificationToUser method, which
/// was the wrong shape for server-initiated push (any connected client
/// could have called it) and had no real caller; removed rather than
/// left alongside the correct IHubContext-based push.
/// </summary>
[Authorize]
public class NotificationHub : Hub
{
}
