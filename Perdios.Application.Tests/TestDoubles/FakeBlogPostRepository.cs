using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeBlogPostRepository : IBlogPostRepository
{
    private readonly List<BlogPost> _items = new();

    public Task<BlogPost> AddAsync(BlogPost entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<BlogPost?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<BlogPost>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<BlogPost>)_items.ToList());
    }

    public void Update(BlogPost entity)
    {
    }

    public void Delete(BlogPost entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<BlogPost>> GetAllAdminAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<BlogPost>)_items.OrderByDescending(x => x.CreatedAt).ToList());
    }

    public Task<BlogPost?> GetByIdWithTagsAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<bool> IsSlugTakenAsync(string slug, long? excludeId, CancellationToken cancellationToken = default)
    {
        var taken = _items.Any(x => x.Slug == slug && x.Id != (excludeId ?? 0));
        return Task.FromResult(taken);
    }

    public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var published = _items.Where(x => x.Status == BlogPostStatus.Published).OrderByDescending(x => x.PublishedAt).ToList();
        var pageItems = published.Skip(Math.Max(page - 1, 0) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(((IReadOnlyList<BlogPost>)pageItems, published.Count));
    }

    public Task<BlogPost?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Slug == slug && x.Status == BlogPostStatus.Published));
    }
}
