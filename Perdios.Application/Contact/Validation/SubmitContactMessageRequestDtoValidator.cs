using FluentValidation;
using Perdios.Application.Contact.Dtos;

namespace Perdios.Application.Contact.Validation;

public sealed class SubmitContactMessageRequestDtoValidator : AbstractValidator<SubmitContactMessageRequestDto>
{
    public SubmitContactMessageRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(5000);
    }
}
