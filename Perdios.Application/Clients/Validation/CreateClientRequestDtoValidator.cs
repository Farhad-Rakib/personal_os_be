using FluentValidation;
using Perdios.Application.Clients.Dtos;

namespace Perdios.Application.Clients.Validation;

public sealed class CreateClientRequestDtoValidator : AbstractValidator<CreateClientRequestDto>
{
    public CreateClientRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.Phone).MaximumLength(50);
        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}
