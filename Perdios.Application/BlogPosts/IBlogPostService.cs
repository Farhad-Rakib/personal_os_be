using Perdios.Application.BlogPosts.Dtos;

namespace Perdios.Application.BlogPosts;

public interface IBlogPostService
{
    Task<IReadOnlyList<BlogPostDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BlogPostDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<BlogPostDto> CreateAsync(CreateBlogPostRequestDto request, CancellationToken cancellationToken = default);
    Task<BlogPostDto> UpdateAsync(long id, UpdateBlogPostRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
