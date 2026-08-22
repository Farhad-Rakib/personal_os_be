using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.PortfolioProjects.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.PortfolioProjects;

public sealed class PortfolioProjectService : IPortfolioProjectService
{
    private readonly IPortfolioProjectRepository _portfolioProjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PortfolioProjectService(IPortfolioProjectRepository portfolioProjectRepository, IUnitOfWork unitOfWork)
    {
        _portfolioProjectRepository = portfolioProjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<PortfolioProjectDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _portfolioProjectRepository.GetAllOrderedAsync(cancellationToken);
        return projects.Select(ToDto).ToList();
    }

    public async Task<PortfolioProjectDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var project = await GetExistingAsync(id, cancellationToken);
        return ToDto(project);
    }

    public async Task<PortfolioProjectDto> CreateAsync(CreatePortfolioProjectRequestDto request, CancellationToken cancellationToken = default)
    {
        var project = new PortfolioProject
        {
            Title = request.Title,
            Description = request.Description,
            LinkUrl = request.LinkUrl,
            RepoUrl = request.RepoUrl,
            ImageUrl = request.ImageUrl,
            IsFeatured = request.IsFeatured,
            TechTags = JoinTags(request.TechTags),
            DisplayOrder = request.DisplayOrder
        };

        await _portfolioProjectRepository.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(project);
    }

    public async Task<PortfolioProjectDto> UpdateAsync(long id, UpdatePortfolioProjectRequestDto request, CancellationToken cancellationToken = default)
    {
        var project = await GetExistingAsync(id, cancellationToken);

        project.Title = request.Title;
        project.Description = request.Description;
        project.LinkUrl = request.LinkUrl;
        project.RepoUrl = request.RepoUrl;
        project.ImageUrl = request.ImageUrl;
        project.IsFeatured = request.IsFeatured;
        project.TechTags = JoinTags(request.TechTags);
        project.DisplayOrder = request.DisplayOrder;

        _portfolioProjectRepository.Update(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(project);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var project = await GetExistingAsync(id, cancellationToken);

        _portfolioProjectRepository.Delete(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<PortfolioProject> GetExistingAsync(long id, CancellationToken cancellationToken)
    {
        return await _portfolioProjectRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new PortfolioProjectNotFoundException();
    }

    private static string? JoinTags(IReadOnlyList<string>? tags) =>
        tags is null || tags.Count == 0 ? null : string.Join(',', tags.Select(t => t.Trim()).Where(t => t.Length > 0));

    private static IReadOnlyList<string> SplitTags(string? techTags) =>
        string.IsNullOrWhiteSpace(techTags) ? [] : techTags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static PortfolioProjectDto ToDto(PortfolioProject project) => new(
        project.Id,
        project.Title,
        project.Description,
        project.LinkUrl,
        project.RepoUrl,
        project.ImageUrl,
        project.IsFeatured,
        SplitTags(project.TechTags),
        project.DisplayOrder);
}
