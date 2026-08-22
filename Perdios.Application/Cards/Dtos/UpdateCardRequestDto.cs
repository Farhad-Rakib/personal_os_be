namespace Perdios.Application.Cards.Dtos;

public sealed record UpdateCardRequestDto(
    string CardNetwork,
    string CardType,
    string CardNumber,
    string Pin,
    string Cvv,
    int ExpiryMonth,
    int ExpiryYear,
    string CardholderName,
    long? BankAccountId,
    decimal? CreditLimit,
    int? BillingCycleDay,
    string? Notes);
