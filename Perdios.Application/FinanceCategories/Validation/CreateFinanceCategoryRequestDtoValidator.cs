using FluentValidation;
using Perdios.Application.FinanceCategories.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.FinanceCategories.Validation;

public sealed class CreateFinanceCategoryRequestDtoValidator : AbstractValidator<CreateFinanceCategoryRequestDto>
{
    public CreateFinanceCategoryRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(t => t == TransactionType.Income || t == TransactionType.Expense)
            .WithMessage("Type must be Income or Expense.");
    }
}
