namespace Perdios.Application.Common.Exceptions;

public sealed class NotificationNotFoundException : AppException
{
    public NotificationNotFoundException()
        : base("Notification not found.", 404)
    {
    }
}
