namespace Perdios.Application.Common.Exceptions;

public sealed class PasswordEntryNotFoundException : AppException
{
    public PasswordEntryNotFoundException()
        : base("Password entry not found.", 404)
    {
    }
}
