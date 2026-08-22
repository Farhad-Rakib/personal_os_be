using FluentValidation;
using Perdios.Application.PasswordEntries.Dtos;

namespace Perdios.Application.PasswordEntries.Validation;

public sealed class GeneratePasswordRequestDtoValidator : AbstractValidator<GeneratePasswordRequestDto>
{
    public GeneratePasswordRequestDtoValidator()
    {
        RuleFor(x => x.Length).InclusiveBetween(4, 128);
        RuleFor(x => x)
            .Must(x => x.IncludeUpper || x.IncludeLower || x.IncludeNumbers || x.IncludeSymbols)
            .WithMessage("Select at least one character set.");
    }
}
