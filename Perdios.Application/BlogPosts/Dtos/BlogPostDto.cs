namespace Perdios.Application.BlogPosts.Dtos;

public sealed record BlogPostDto(
    long Id,
    string Title,
    string Slug,
    string Content,
    string Status,
    DateTime? PublishedAt,
    IReadOnlyList<string> Tags);
