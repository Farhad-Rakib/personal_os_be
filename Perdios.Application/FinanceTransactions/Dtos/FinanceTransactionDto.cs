namespace Perdios.Application.FinanceTransactions.Dtos;

public sealed record FinanceTransactionDto(
    long Id,
    DateTime Date,
    decimal Amount,
    string Type,
    long FinanceCategoryId,
    string CategoryName,
    long? BankAccountId,
    string? Description,
    long? RecurringTemplateId);
