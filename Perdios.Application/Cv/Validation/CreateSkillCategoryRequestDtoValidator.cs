using FluentValidation;
using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv.Validation;

public sealed class CreateSkillCategoryRequestDtoValidator : AbstractValidator<CreateSkillCategoryRequestDto>
{
    public CreateSkillCategoryRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Skills).NotEmpty();
    }
}
