using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IBlogPostRepository : IRepository<BlogPost>
{
    Task<IReadOnlyList<BlogPost>> GetAllAdminAsync(CancellationToken cancellationToken = default);
    Task<BlogPost?> GetByIdWithTagsAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> IsSlugTakenAsync(string slug, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>Published only, newest first, at the query level — never filtered client-side.</summary>
    Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Published only — returns null for a draft or missing slug alike, so callers can't distinguish the two.</summary>
    Task<BlogPost?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
