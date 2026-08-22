using FluentValidation;
using Perdios.Application.LearningItems.Dtos;

namespace Perdios.Application.LearningItems.Validation;

public sealed class AddProgressNoteRequestDtoValidator : AbstractValidator<AddProgressNoteRequestDto>
{
    public AddProgressNoteRequestDtoValidator()
    {
        RuleFor(x => x.Note).NotEmpty().MaximumLength(4000);
    }
}
