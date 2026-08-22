using FluentValidation;
using Perdios.Application.Investments.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.Investments.Validation;

public sealed class UpdateInvestmentRequestDtoValidator : AbstractValidator<UpdateInvestmentRequestDto>
{
    private static readonly string[] PrincipalBearingTypes =
    [
        InvestmentType.FixedDeposit,
        InvestmentType.TreasuryBill,
        InvestmentType.SavingsCertificate
    ];

    public UpdateInvestmentRequestDtoValidator()
    {
        RuleFor(x => x.InstitutionName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PurchaseDate).NotEmpty();
        RuleFor(x => x.AccountOrCertificateNumber).MaximumLength(100);
        RuleFor(x => x.Notes).MaximumLength(2000);

        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(t => t == InvestmentType.FixedDeposit || t == InvestmentType.Security || t == InvestmentType.TreasuryBill || t == InvestmentType.SavingsCertificate)
            .WithMessage("Type must be FixedDeposit, Security, TreasuryBill, or SavingsCertificate.");

        RuleFor(x => x.PrincipalAmount)
            .NotNull().GreaterThan(0)
            .When(x => PrincipalBearingTypes.Contains(x.Type))
            .WithMessage("Principal amount is required for this investment type.");

        RuleFor(x => x.InterestRate)
            .NotNull().GreaterThanOrEqualTo(0)
            .When(x => PrincipalBearingTypes.Contains(x.Type))
            .WithMessage("Interest rate is required for this investment type.");

        RuleFor(x => x.MaturityDate)
            .NotNull()
            .When(x => PrincipalBearingTypes.Contains(x.Type))
            .WithMessage("Maturity date is required for this investment type.");

        RuleFor(x => x.Quantity)
            .NotNull().GreaterThan(0)
            .When(x => x.Type == InvestmentType.Security)
            .WithMessage("Quantity is required for a Security investment.");

        RuleFor(x => x.CurrentUnitPrice)
            .NotNull().GreaterThanOrEqualTo(0)
            .When(x => x.Type == InvestmentType.Security)
            .WithMessage("Current unit price is required for a Security investment.");
    }
}
