namespace Perdios.Application.PortfolioProjects.Dtos;

public sealed record CreatePortfolioProjectRequestDto(
    string Title,
    string? Description,
    string? LinkUrl,
    string? RepoUrl,
    string? ImageUrl,
    bool IsFeatured,
    IReadOnlyList<string>? TechTags,
    int DisplayOrder);
