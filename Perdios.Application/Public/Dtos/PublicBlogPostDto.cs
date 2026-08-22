namespace Perdios.Application.Public.Dtos;

public sealed record PublicBlogPostDto(
    string Slug,
    string Title,
    string Content,
    int ReadTimeMinutes,
    DateTime? PublishedAt,
    IReadOnlyList<string> Tags);
