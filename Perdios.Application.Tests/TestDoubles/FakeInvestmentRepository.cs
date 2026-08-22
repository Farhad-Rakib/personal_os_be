using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeInvestmentRepository : IInvestmentRepository
{
    private readonly List<Investment> _items = new();

    public Task<Investment> AddAsync(Investment entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Investment?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<Investment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Investment>)_items.ToList());
    }

    public void Update(Investment entity)
    {
    }

    public void Delete(Investment entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<Investment>> GetAllByUserIdAsync(long userId, string? type, CancellationToken cancellationToken = default)
    {
        var query = _items.Where(x => x.UserId == userId);
        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(x => x.Type == type);
        return Task.FromResult((IReadOnlyList<Investment>)query.ToList());
    }

    public Task<Investment?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }
}
