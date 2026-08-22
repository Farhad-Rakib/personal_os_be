using FluentValidation;
using Perdios.Application.Cards.Dtos;

namespace Perdios.Application.Cards.Validation;

public sealed class RevealCardFieldRequestDtoValidator : AbstractValidator<RevealCardFieldRequestDto>
{
    public RevealCardFieldRequestDtoValidator()
    {
        RuleFor(x => x.Field)
            .NotEmpty()
            .Must(f => f is "number" or "pin" or "cvv")
            .WithMessage("Field must be one of: number, pin, cvv.");
    }
}
