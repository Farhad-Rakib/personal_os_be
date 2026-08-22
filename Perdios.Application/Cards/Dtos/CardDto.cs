namespace Perdios.Application.Cards.Dtos;

public sealed record CardDto(
    long Id,
    string CardNetwork,
    string CardType,
    string CardNumberLast4,
    int ExpiryMonth,
    int ExpiryYear,
    string CardholderName,
    long? BankAccountId,
    decimal? CreditLimit,
    int? BillingCycleDay,
    string? Notes);
