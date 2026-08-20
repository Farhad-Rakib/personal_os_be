using FluentValidation;
using Perdios.Application.Auth.Dtos;

namespace Perdios.Application.Auth.Validation;

public sealed class RevokeRefreshTokenRequestDtoValidator : AbstractValidator<RevokeRefreshTokenRequestDto>
{
    public RevokeRefreshTokenRequestDtoValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}
