namespace Perdios.Application.Notifications.Dtos;

public sealed record NotificationDto(
    long Id,
    string Type,
    string Message,
    bool IsRead,
    DateTime CreatedAt,
    string? SourceType,
    long? SourceId,
    string? LinkPath
);
