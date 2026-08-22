namespace Perdios.Application.BankAccounts.Dtos;

public sealed record BalanceHistoryDto(
    long Id,
    decimal PreviousBalance,
    decimal NewBalance,
    string? Note,
    DateTime CreatedAt);
