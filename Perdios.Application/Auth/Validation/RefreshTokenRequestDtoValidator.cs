using FluentValidation;
using Perdios.Application.Auth.Dtos;

namespace Perdios.Application.Auth.Validation;

public sealed class RefreshTokenRequestDtoValidator : AbstractValidator<RefreshTokenRequestDto>
{
    public RefreshTokenRequestDtoValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}
