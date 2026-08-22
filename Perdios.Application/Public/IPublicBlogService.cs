using Perdios.Application.Public.Dtos;

namespace Perdios.Application.Public;

public interface IPublicBlogService
{
    Task<PublicBlogPostPageDto> GetPublishedPostsAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Throws BlogPostNotFoundException for a missing OR unpublished slug — the two are indistinguishable to a public caller.</summary>
    Task<PublicBlogPostDto> GetPublishedPostBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
