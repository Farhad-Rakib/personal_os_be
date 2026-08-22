using FluentValidation;
using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv.Validation;

public sealed class UpdateEducationEntryRequestDtoValidator : AbstractValidator<UpdateEducationEntryRequestDto>
{
    public UpdateEducationEntryRequestDtoValidator()
    {
        RuleFor(x => x.Degree).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Institution).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Location).MaximumLength(200);
        RuleFor(x => x.StartLabel).NotEmpty().MaximumLength(50);
        RuleFor(x => x.EndLabel).MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}
