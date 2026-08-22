namespace Perdios.Application.Common.Exceptions;

public sealed class BankAccountNotFoundException : AppException
{
    public BankAccountNotFoundException()
        : base("Bank account not found.", 404)
    {
    }
}
