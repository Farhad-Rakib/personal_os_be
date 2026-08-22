namespace Perdios.Application.Common.Exceptions;

public sealed class CardNotFoundException : AppException
{
    public CardNotFoundException()
        : base("Card not found.", 404)
    {
    }
}
