using FluentValidation;
using Perdios.Application.PortfolioProjects.Dtos;

namespace Perdios.Application.PortfolioProjects.Validation;

public sealed class CreatePortfolioProjectRequestDtoValidator : AbstractValidator<CreatePortfolioProjectRequestDto>
{
    public CreatePortfolioProjectRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.LinkUrl).MaximumLength(500);
        RuleFor(x => x.ImageUrl).MaximumLength(500);
        RuleFor(x => x.RepoUrl).MaximumLength(500);
    }
}
