using FluentValidation;
using Perdios.Application.Vault.Dtos;

namespace Perdios.Application.Vault.Validation;

public sealed class VaultSetupRequestDtoValidator : AbstractValidator<VaultSetupRequestDto>
{
    public VaultSetupRequestDtoValidator()
    {
        RuleFor(x => x.Pin)
            .NotEmpty()
            .Matches("^[0-9]{4,8}$").WithMessage("PIN must be 4-8 digits.");

        RuleFor(x => x.ConfirmPin)
            .Equal(x => x.Pin).WithMessage("PIN and confirmation do not match.");
    }
}
