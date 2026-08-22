using FluentValidation;
using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv.Validation;

public sealed class UpdateWorkExperienceRequestDtoValidator : AbstractValidator<UpdateWorkExperienceRequestDto>
{
    public UpdateWorkExperienceRequestDtoValidator()
    {
        RuleFor(x => x.Role).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Company).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Location).MaximumLength(200);
        RuleFor(x => x.StartLabel).NotEmpty().MaximumLength(50);
        RuleFor(x => x.EndLabel).MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}
