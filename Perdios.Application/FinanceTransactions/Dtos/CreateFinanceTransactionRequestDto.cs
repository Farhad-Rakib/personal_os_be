namespace Perdios.Application.FinanceTransactions.Dtos;

public sealed record CreateFinanceTransactionRequestDto(
    DateTime Date,
    decimal Amount,
    string Type,
    long FinanceCategoryId,
    long? BankAccountId,
    string? Description);
