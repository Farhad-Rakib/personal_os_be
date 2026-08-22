using FluentValidation;
using Perdios.Application.Vault.Dtos;

namespace Perdios.Application.Vault.Validation;

public sealed class VaultChangePinRequestDtoValidator : AbstractValidator<VaultChangePinRequestDto>
{
    public VaultChangePinRequestDtoValidator()
    {
        RuleFor(x => x.CurrentPin)
            .NotEmpty()
            .Matches("^[0-9]{4,8}$").WithMessage("PIN must be 4-8 digits.");

        RuleFor(x => x.NewPin)
            .NotEmpty()
            .Matches("^[0-9]{4,8}$").WithMessage("PIN must be 4-8 digits.");

        RuleFor(x => x.ConfirmNewPin)
            .Equal(x => x.NewPin).WithMessage("PIN and confirmation do not match.");

        RuleFor(x => x.NewPin)
            .NotEqual(x => x.CurrentPin).WithMessage("New PIN must be different from the current PIN.");
    }
}
