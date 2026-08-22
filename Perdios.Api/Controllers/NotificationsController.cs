using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Notifications;
using Perdios.Application.Notifications.Dtos;

namespace Perdios.Api.Controllers;

/// <summary>
/// Own notifications only — self-filtered by the caller's user id claim,
/// not a permission policy. Every action still re-derives the current
/// user id server-side and the service layer checks ownership before any
/// mutation, so a notification id belonging to another user can't be
/// read, marked read, or deleted just by guessing its id.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<NotificationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var notifications = await _notificationService.GetNotificationsAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<NotificationDto>>.SuccessResponse(notifications, "Notifications retrieved successfully"));
    }

    [HttpPost("{id:long}/mark-read")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkRead(long id, CancellationToken cancellationToken)
    {
        await _notificationService.MarkAsReadAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Notification marked as read"));
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _notificationService.DeleteNotificationAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Notification deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
