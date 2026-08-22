namespace Perdios.Application.Common.Exceptions;

public sealed class InvalidImageFileException : AppException
{
    public InvalidImageFileException(string message)
        : base(message, 400)
    {
    }
}
