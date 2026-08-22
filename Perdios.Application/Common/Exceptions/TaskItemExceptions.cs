namespace Perdios.Application.Common.Exceptions;

public sealed class TaskItemNotFoundException : AppException
{
    public TaskItemNotFoundException()
        : base("Task not found.", 404)
    {
    }
}
