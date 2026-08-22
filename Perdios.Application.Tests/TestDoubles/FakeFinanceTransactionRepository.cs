using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeFinanceTransactionRepository : IFinanceTransactionRepository
{
    private readonly List<FinanceTransaction> _items = new();

    public Task<FinanceTransaction> AddAsync(FinanceTransaction entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<FinanceTransaction?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<FinanceTransaction>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<FinanceTransaction>)_items.ToList());
    }

    public void Update(FinanceTransaction entity)
    {
    }

    public void Delete(FinanceTransaction entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<FinanceTransaction>> GetAllByUserIdAsync(
        long userId, DateTime? from, DateTime? to, long? categoryId, string? type, CancellationToken cancellationToken = default)
    {
        var query = _items.Where(x => x.UserId == userId);

        if (from.HasValue) query = query.Where(x => x.Date >= from.Value);
        if (to.HasValue) query = query.Where(x => x.Date <= to.Value);
        if (categoryId.HasValue) query = query.Where(x => x.FinanceCategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(type)) query = query.Where(x => x.Type == type);

        return Task.FromResult((IReadOnlyList<FinanceTransaction>)query.OrderByDescending(x => x.Date).ToList());
    }

    public Task<FinanceTransaction?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }
}
