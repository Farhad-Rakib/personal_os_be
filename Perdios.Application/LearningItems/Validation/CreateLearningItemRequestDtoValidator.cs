using FluentValidation;
using Perdios.Application.LearningItems.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.LearningItems.Validation;

public sealed class CreateLearningItemRequestDtoValidator : AbstractValidator<CreateLearningItemRequestDto>
{
    public CreateLearningItemRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SourceUrl).MaximumLength(500);
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(t => t == LearningItemType.Course || t == LearningItemType.Book || t == LearningItemType.Skill || t == LearningItemType.Other)
            .WithMessage("Type must be Course, Book, Skill, or Other.");
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s == LearningItemStatus.Planned || s == LearningItemStatus.InProgress || s == LearningItemStatus.Completed)
            .WithMessage("Status must be Planned, InProgress, or Completed.");
    }
}
