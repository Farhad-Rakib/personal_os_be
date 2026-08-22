using FluentValidation;
using Perdios.Application.Projects.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.Projects.Validation;

public sealed class UpdateProjectRequestDtoValidator : AbstractValidator<UpdateProjectRequestDto>
{
    public UpdateProjectRequestDtoValidator()
    {
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.RateType)
            .NotEmpty()
            .Must(t => t == ProjectRateType.Fixed || t == ProjectRateType.Hourly)
            .WithMessage("Rate type must be Fixed or Hourly.");
        RuleFor(x => x.Rate).GreaterThan(0);
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s == ProjectStatus.Active || s == ProjectStatus.Completed || s == ProjectStatus.OnHold)
            .WithMessage("Status must be Active, Completed, or OnHold.");
    }
}
