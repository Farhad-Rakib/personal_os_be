using FluentValidation;
using Perdios.Application.Tasks.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tasks.Validation;

public sealed class UpdateTaskItemRequestDtoValidator : AbstractValidator<UpdateTaskItemRequestDto>
{
    public UpdateTaskItemRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Priority)
            .NotEmpty()
            .Must(p => p == TaskItemPriority.Low || p == TaskItemPriority.Medium || p == TaskItemPriority.High)
            .WithMessage("Priority must be Low, Medium, or High.");
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s == TaskItemStatus.Todo || s == TaskItemStatus.InProgress || s == TaskItemStatus.Done)
            .WithMessage("Status must be Todo, InProgress, or Done.");
    }
}
