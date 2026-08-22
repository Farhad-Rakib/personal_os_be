using System.Text.RegularExpressions;
using Perdios.Application.BlogPosts.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.BlogPosts;

public sealed partial class BlogPostService : IBlogPostService
{
    private readonly IBlogPostRepository _blogPostRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BlogPostService(IBlogPostRepository blogPostRepository, ITagRepository tagRepository, IUnitOfWork unitOfWork)
    {
        _blogPostRepository = blogPostRepository;
        _tagRepository = tagRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<BlogPostDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var posts = await _blogPostRepository.GetAllAdminAsync(cancellationToken);
        return posts.Select(ToDto).ToList();
    }

    public async Task<BlogPostDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var post = await GetExistingAsync(id, cancellationToken);
        return ToDto(post);
    }

    public async Task<BlogPostDto> CreateAsync(CreateBlogPostRequestDto request, CancellationToken cancellationToken = default)
    {
        var slug = string.IsNullOrWhiteSpace(request.Slug) ? Slugify(request.Title) : request.Slug.Trim();

        if (await _blogPostRepository.IsSlugTakenAsync(slug, null, cancellationToken))
            throw new DuplicateSlugException(slug);

        var post = new BlogPost
        {
            Title = request.Title,
            Slug = slug,
            Content = request.Content,
            Status = request.Status,
            PublishedAt = request.Status == BlogPostStatus.Published ? DateTime.UtcNow : null
        };

        await ApplyTagsAsync(post, request.Tags, cancellationToken);

        await _blogPostRepository.AddAsync(post, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(post);
    }

    public async Task<BlogPostDto> UpdateAsync(long id, UpdateBlogPostRequestDto request, CancellationToken cancellationToken = default)
    {
        var post = await GetExistingAsync(id, cancellationToken);

        if (await _blogPostRepository.IsSlugTakenAsync(request.Slug, id, cancellationToken))
            throw new DuplicateSlugException(request.Slug);

        post.Title = request.Title;
        post.Slug = request.Slug;
        post.Content = request.Content;

        // PublishedAt records the *first* time a post went live — editing
        // an already-published post again doesn't reset it, and toggling
        // back to Draft doesn't clear it either (re-publishing later
        // keeps the original date rather than looking freshly posted).
        if (request.Status == BlogPostStatus.Published && post.PublishedAt is null)
        {
            post.PublishedAt = DateTime.UtcNow;
        }
        post.Status = request.Status;

        await ApplyTagsAsync(post, request.Tags, cancellationToken);

        _blogPostRepository.Update(post);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(post);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var post = await GetExistingAsync(id, cancellationToken);

        _blogPostRepository.Delete(post);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ApplyTagsAsync(BlogPost post, IReadOnlyList<string>? tagNames, CancellationToken cancellationToken)
    {
        post.BlogPostTags.Clear();

        var tags = await _tagRepository.GetOrCreateManyAsync(tagNames ?? [], cancellationToken);
        foreach (var tag in tags)
        {
            post.BlogPostTags.Add(new BlogPostTag { BlogPost = post, Tag = tag });
        }
    }

    private async Task<BlogPost> GetExistingAsync(long id, CancellationToken cancellationToken)
    {
        return await _blogPostRepository.GetByIdWithTagsAsync(id, cancellationToken)
            ?? throw new BlogPostNotFoundException();
    }

    private static string Slugify(string title)
    {
        var lower = title.Trim().ToLowerInvariant();
        var withoutInvalidChars = NonSlugCharsRegex().Replace(lower, "");
        var hyphenated = WhitespaceOrHyphenRunsRegex().Replace(withoutInvalidChars, "-");
        return hyphenated.Trim('-');
    }

    private static BlogPostDto ToDto(BlogPost post) => new(
        post.Id,
        post.Title,
        post.Slug,
        post.Content,
        post.Status,
        post.PublishedAt,
        post.BlogPostTags.Select(bpt => bpt.Tag.Name).OrderBy(n => n).ToList());

    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex NonSlugCharsRegex();

    [GeneratedRegex(@"[\s-]+")]
    private static partial Regex WhitespaceOrHyphenRunsRegex();
}
