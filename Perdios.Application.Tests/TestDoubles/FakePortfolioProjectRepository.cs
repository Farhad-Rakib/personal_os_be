using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakePortfolioProjectRepository : IPortfolioProjectRepository
{
    private readonly List<PortfolioProject> _items = new();

    public Task<PortfolioProject> AddAsync(PortfolioProject entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<PortfolioProject?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<PortfolioProject>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<PortfolioProject>)_items.ToList());
    }

    public void Update(PortfolioProject entity)
    {
    }

    public void Delete(PortfolioProject entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<PortfolioProject>> GetAllOrderedAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<PortfolioProject>)_items.OrderBy(x => x.DisplayOrder).ToList());
    }
}
