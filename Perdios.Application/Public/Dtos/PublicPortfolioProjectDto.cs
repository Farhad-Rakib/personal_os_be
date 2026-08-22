namespace Perdios.Application.Public.Dtos;

public sealed record PublicPortfolioProjectDto(
    string Title,
    string? Description,
    string? LinkUrl,
    string? RepoUrl,
    string? ImageUrl,
    bool IsFeatured,
    IReadOnlyList<string> TechTags);
