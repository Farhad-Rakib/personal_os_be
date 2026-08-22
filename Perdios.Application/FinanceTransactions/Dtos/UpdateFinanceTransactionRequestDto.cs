namespace Perdios.Application.FinanceTransactions.Dtos;

public sealed record UpdateFinanceTransactionRequestDto(
    DateTime Date,
    decimal Amount,
    string Type,
    long FinanceCategoryId,
    long? BankAccountId,
    string? Description);
