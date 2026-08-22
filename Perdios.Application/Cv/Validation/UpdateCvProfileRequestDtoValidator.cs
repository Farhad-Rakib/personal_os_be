using FluentValidation;
using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv.Validation;

public sealed class UpdateCvProfileRequestDtoValidator : AbstractValidator<UpdateCvProfileRequestDto>
{
    public UpdateCvProfileRequestDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Bio).NotEmpty();
        RuleFor(x => x.ResumeUrl).MaximumLength(500);
    }
}
