using FluentValidation;
using Perdios.Application.PasswordEntries.Dtos;

namespace Perdios.Application.PasswordEntries.Validation;

public sealed class CreatePasswordEntryRequestDtoValidator : AbstractValidator<CreatePasswordEntryRequestDto>
{
    public CreatePasswordEntryRequestDtoValidator()
    {
        RuleFor(x => x.SiteName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Url).MaximumLength(500);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.Category).MaximumLength(100);
        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}
