using FluentValidation;
using Perdios.Application.BlogPosts.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.BlogPosts.Validation;

public sealed class UpdateBlogPostRequestDtoValidator : AbstractValidator<UpdateBlogPostRequestDto>
{
    public UpdateBlogPostRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(200).Matches("^[a-z0-9]+(-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase, alphanumeric, and hyphen-separated.");
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s == BlogPostStatus.Draft || s == BlogPostStatus.Published)
            .WithMessage("Status must be Draft or Published.");
    }
}
