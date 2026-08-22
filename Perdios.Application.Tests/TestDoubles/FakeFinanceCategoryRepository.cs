using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeFinanceCategoryRepository : IFinanceCategoryRepository
{
    private readonly List<FinanceCategory> _items = new();
    public HashSet<long> InUseCategoryIds { get; } = new();

    public Task<FinanceCategory> AddAsync(FinanceCategory entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<FinanceCategory?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<FinanceCategory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<FinanceCategory>)_items.ToList());
    }

    public void Update(FinanceCategory entity)
    {
    }

    public void Delete(FinanceCategory entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<FinanceCategory>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<FinanceCategory>)_items.Where(x => x.UserId == userId).ToList());
    }

    public Task<FinanceCategory?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }

    public Task<bool> IsInUseAsync(long categoryId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(InUseCategoryIds.Contains(categoryId));
    }
}
