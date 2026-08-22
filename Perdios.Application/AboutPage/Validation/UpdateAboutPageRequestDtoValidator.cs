using FluentValidation;
using Perdios.Application.AboutPage.Dtos;

namespace Perdios.Application.AboutPage.Validation;

public sealed class UpdateAboutPageRequestDtoValidator : AbstractValidator<UpdateAboutPageRequestDto>
{
    public UpdateAboutPageRequestDtoValidator()
    {
        RuleFor(x => x.Content).NotEmpty();
    }
}
