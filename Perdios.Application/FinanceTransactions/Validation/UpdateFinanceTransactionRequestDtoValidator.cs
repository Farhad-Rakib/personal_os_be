using FluentValidation;
using Perdios.Application.FinanceTransactions.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.FinanceTransactions.Validation;

public sealed class UpdateFinanceTransactionRequestDtoValidator : AbstractValidator<UpdateFinanceTransactionRequestDto>
{
    public UpdateFinanceTransactionRequestDtoValidator()
    {
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(t => t == TransactionType.Income || t == TransactionType.Expense)
            .WithMessage("Type must be Income or Expense.");
        RuleFor(x => x.FinanceCategoryId).GreaterThan(0);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}
