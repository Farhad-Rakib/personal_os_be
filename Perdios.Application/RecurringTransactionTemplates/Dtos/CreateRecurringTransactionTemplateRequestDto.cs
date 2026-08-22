namespace Perdios.Application.RecurringTransactionTemplates.Dtos;

public sealed record CreateRecurringTransactionTemplateRequestDto(
    long FinanceCategoryId,
    long? BankAccountId,
    decimal Amount,
    string Type,
    string? Description,
    string Frequency,
    DateTime NextDueDate,
    bool IsActive);
