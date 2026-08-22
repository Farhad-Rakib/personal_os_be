namespace Perdios.Application.Common.Exceptions;

public sealed class InvestmentNotFoundException : AppException
{
    public InvestmentNotFoundException()
        : base("Investment not found.", 404)
    {
    }
}

public sealed class InvalidInvestmentOperationException : AppException
{
    public InvalidInvestmentOperationException(string message)
        : base(message, 400)
    {
    }
}
