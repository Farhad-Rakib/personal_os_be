using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class BlogPostRepository : BaseRepository<BlogPost>, IBlogPostRepository
{
    public BlogPostRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<BlogPost>> GetAllAdminAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.BlogPosts
            .AsNoTracking()
            .Include(x => x.BlogPostTags).ThenInclude(x => x.Tag)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<BlogPost?> GetByIdWithTagsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(x => x.BlogPostTags).ThenInclude(x => x.Tag)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> IsSlugTakenAsync(string slug, long? excludeId, CancellationToken cancellationToken = default)
    {
        return await DbContext.BlogPosts.AnyAsync(
            x => x.Slug == slug && x.Id != (excludeId ?? 0),
            cancellationToken);
    }

    public async Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = DbContext.BlogPosts
            .AsNoTracking()
            .Include(x => x.BlogPostTags).ThenInclude(x => x.Tag)
            .Where(x => x.Status == BlogPostStatus.Published);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.PublishedAt)
            .Skip(Math.Max(page - 1, 0) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<BlogPost?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await DbContext.BlogPosts
            .AsNoTracking()
            .Include(x => x.BlogPostTags).ThenInclude(x => x.Tag)
            .FirstOrDefaultAsync(x => x.Slug == slug && x.Status == BlogPostStatus.Published, cancellationToken);
    }
}
