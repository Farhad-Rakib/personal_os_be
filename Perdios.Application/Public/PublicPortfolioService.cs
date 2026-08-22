using Perdios.Application.Common.Interfaces;
using Perdios.Application.Public.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Public;

public sealed class PublicPortfolioService : IPublicPortfolioService
{
    private readonly IPortfolioProjectRepository _portfolioProjectRepository;

    public PublicPortfolioService(IPortfolioProjectRepository portfolioProjectRepository)
    {
        _portfolioProjectRepository = portfolioProjectRepository;
    }

    public async Task<IReadOnlyList<PublicPortfolioProjectDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _portfolioProjectRepository.GetAllOrderedAsync(cancellationToken);
        return projects.Select(ToDto).ToList();
    }

    private static PublicPortfolioProjectDto ToDto(PortfolioProject project) => new(
        project.Title,
        project.Description,
        project.LinkUrl,
        project.RepoUrl,
        project.ImageUrl,
        project.IsFeatured,
        string.IsNullOrWhiteSpace(project.TechTags)
            ? []
            : project.TechTags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
}
