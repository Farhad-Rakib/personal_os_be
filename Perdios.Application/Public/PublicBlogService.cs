using System.Text.RegularExpressions;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Public.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Public;

public sealed class PublicBlogService : IPublicBlogService
{
    private readonly IBlogPostRepository _blogPostRepository;

    public PublicBlogService(IBlogPostRepository blogPostRepository)
    {
        _blogPostRepository = blogPostRepository;
    }

    public async Task<PublicBlogPostPageDto> GetPublishedPostsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _blogPostRepository.GetPublishedPagedAsync(page, pageSize, cancellationToken);
        return new PublicBlogPostPageDto(items.Select(ToSummaryDto).ToList(), page, pageSize, totalCount);
    }

    public async Task<PublicBlogPostDto> GetPublishedPostBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var post = await _blogPostRepository.GetPublishedBySlugAsync(slug, cancellationToken)
            ?? throw new BlogPostNotFoundException();

        return ToDto(post);
    }

    private static PublicBlogPostSummaryDto ToSummaryDto(BlogPost post) => new(
        post.Slug,
        post.Title,
        BuildExcerpt(post.Content),
        EstimateReadTimeMinutes(post.Content),
        post.PublishedAt,
        post.BlogPostTags.Select(bpt => bpt.Tag.Name).OrderBy(n => n).ToList());

    private static PublicBlogPostDto ToDto(BlogPost post) => new(
        post.Slug,
        post.Title,
        post.Content,
        EstimateReadTimeMinutes(post.Content),
        post.PublishedAt,
        post.BlogPostTags.Select(bpt => bpt.Tag.Name).OrderBy(n => n).ToList());

    private const int ExcerptMaxLength = 160;
    private const int WordsPerMinute = 200;

    private static readonly Regex MarkdownStripPattern = new(
        @"!\[[^\]]*\]\([^\)]*\)|\[([^\]]*)\]\([^\)]*\)|[#*_`>~-]|```[a-zA-Z]*",
        RegexOptions.Compiled);

    /// <summary>
    /// Rough Markdown-to-plaintext reduction for card previews — good
    /// enough for a short excerpt, not a full renderer. Keeps link text,
    /// drops image syntax and formatting markers entirely.
    /// </summary>
    private static string BuildExcerpt(string content)
    {
        var plainText = MarkdownStripPattern.Replace(content, "$1");
        plainText = Regex.Replace(plainText, @"\s+", " ").Trim();

        if (plainText.Length <= ExcerptMaxLength)
            return plainText;

        var truncated = plainText[..ExcerptMaxLength];
        var lastSpace = truncated.LastIndexOf(' ');
        if (lastSpace > 0)
            truncated = truncated[..lastSpace];

        return truncated.TrimEnd() + "…";
    }

    private static int EstimateReadTimeMinutes(string content)
    {
        var wordCount = content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        return Math.Max(1, (int)Math.Ceiling(wordCount / (double)WordsPerMinute));
    }
}
