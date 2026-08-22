namespace Perdios.Application.RecurringTransactionTemplates.Dtos;

public sealed record RecurringTransactionTemplateDto(
    long Id,
    long FinanceCategoryId,
    string CategoryName,
    long? BankAccountId,
    decimal Amount,
    string Type,
    string? Description,
    string Frequency,
    DateTime NextDueDate,
    bool IsActive);
