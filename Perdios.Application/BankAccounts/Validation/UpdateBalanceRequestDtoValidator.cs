using FluentValidation;
using Perdios.Application.BankAccounts.Dtos;

namespace Perdios.Application.BankAccounts.Validation;

public sealed class UpdateBalanceRequestDtoValidator : AbstractValidator<UpdateBalanceRequestDto>
{
    public UpdateBalanceRequestDtoValidator()
    {
        RuleFor(x => x.Note).MaximumLength(500);
    }
}
