namespace Perdios.Application.BlogPosts.Dtos;

public sealed record UpdateBlogPostRequestDto(
    string Title,
    string Slug,
    string Content,
    string Status,
    IReadOnlyList<string>? Tags);
