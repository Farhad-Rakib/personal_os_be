using FluentValidation;
using Perdios.Application.BankAccounts.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.BankAccounts.Validation;

public sealed class UpdateBankAccountRequestDtoValidator : AbstractValidator<UpdateBankAccountRequestDto>
{
    public UpdateBankAccountRequestDtoValidator()
    {
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AccountType)
            .NotEmpty()
            .Must(t => t == BankAccountType.Savings || t == BankAccountType.Current)
            .WithMessage("Account type must be Savings or Current.");
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10);
        RuleFor(x => x.BranchName).MaximumLength(200);
        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}
