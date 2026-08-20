using FluentValidation;
using Perdios.Application.Auth.Dtos;

namespace Perdios.Application.Auth.Validation;

public sealed class ForgotPasswordRequestDtoValidator : AbstractValidator<ForgotPasswordRequestDto>
{
    public ForgotPasswordRequestDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
