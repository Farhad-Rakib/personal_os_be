namespace Perdios.Application.Common.Exceptions;

public sealed class ContactMessageNotFoundException : AppException
{
    public ContactMessageNotFoundException()
        : base("Contact message not found.", 404)
    {
    }
}
