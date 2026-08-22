using FluentValidation;
using Perdios.Application.PropertyDocuments.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.PropertyDocuments.Validation;

public sealed class CreatePropertyDocumentRequestDtoValidator : AbstractValidator<CreatePropertyDocumentRequestDto>
{
    private static readonly string[] ValidCategories =
    [
        DocumentCategory.Property,
        DocumentCategory.Vehicle,
        DocumentCategory.Insurance,
        DocumentCategory.Warranty,
        DocumentCategory.IdentityDocument,
        DocumentCategory.Other
    ];

    public CreatePropertyDocumentRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Category).NotEmpty().Must(c => ValidCategories.Contains(c))
            .WithMessage($"Category must be one of: {string.Join(", ", ValidCategories)}.");
        RuleFor(x => x.IssuingAuthority).MaximumLength(200);
        RuleFor(x => x.Notes).MaximumLength(2000);
        RuleFor(x => x.ExpiryDate)
            .GreaterThanOrEqualTo(x => x.IssueDate)
            .When(x => x.IssueDate.HasValue && x.ExpiryDate.HasValue)
            .WithMessage("Expiry date must be on or after the issue date.");
    }
}
