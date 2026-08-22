using FluentValidation;
using Perdios.Application.RecurringTransactionTemplates.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.RecurringTransactionTemplates.Validation;

public sealed class UpdateRecurringTransactionTemplateRequestDtoValidator : AbstractValidator<UpdateRecurringTransactionTemplateRequestDto>
{
    public UpdateRecurringTransactionTemplateRequestDtoValidator()
    {
        RuleFor(x => x.FinanceCategoryId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(t => t == TransactionType.Income || t == TransactionType.Expense)
            .WithMessage("Type must be Income or Expense.");
        RuleFor(x => x.Frequency)
            .NotEmpty()
            .Must(f => f == RecurringFrequency.Weekly || f == RecurringFrequency.Monthly || f == RecurringFrequency.Yearly)
            .WithMessage("Frequency must be Weekly, Monthly, or Yearly.");
        RuleFor(x => x.NextDueDate).NotEmpty();
        RuleFor(x => x.Description).MaximumLength(500);
    }
}
