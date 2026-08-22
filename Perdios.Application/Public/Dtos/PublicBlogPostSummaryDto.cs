namespace Perdios.Application.Public.Dtos;

/// <summary>
/// Hand-scoped for the public listing endpoint — deliberately does not
/// reuse Perdios.Application.BlogPosts.Dtos.BlogPostDto, so a field added
/// there later (e.g. an internal note) can't leak here just by existing.
/// </summary>
public sealed record PublicBlogPostSummaryDto(
    string Slug,
    string Title,
    string Excerpt,
    int ReadTimeMinutes,
    DateTime? PublishedAt,
    IReadOnlyList<string> Tags);
