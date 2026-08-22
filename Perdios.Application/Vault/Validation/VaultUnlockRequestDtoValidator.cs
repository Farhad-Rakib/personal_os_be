using FluentValidation;
using Perdios.Application.Vault.Dtos;

namespace Perdios.Application.Vault.Validation;

public sealed class VaultUnlockRequestDtoValidator : AbstractValidator<VaultUnlockRequestDto>
{
    public VaultUnlockRequestDtoValidator()
    {
        RuleFor(x => x.Pin)
            .NotEmpty()
            .Matches("^[0-9]{4,8}$").WithMessage("PIN must be 4-8 digits.");
    }
}
