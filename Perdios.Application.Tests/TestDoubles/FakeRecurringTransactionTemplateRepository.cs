using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeRecurringTransactionTemplateRepository : IRecurringTransactionTemplateRepository
{
    private readonly List<RecurringTransactionTemplate> _items = new();

    public Task<RecurringTransactionTemplate> AddAsync(RecurringTransactionTemplate entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<RecurringTransactionTemplate?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<RecurringTransactionTemplate>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<RecurringTransactionTemplate>)_items.ToList());
    }

    public void Update(RecurringTransactionTemplate entity)
    {
    }

    public void Delete(RecurringTransactionTemplate entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<RecurringTransactionTemplate>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<RecurringTransactionTemplate>)_items.Where(x => x.UserId == userId).ToList());
    }

    public Task<RecurringTransactionTemplate?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }

    public Task<IReadOnlyList<RecurringTransactionTemplate>> GetDueTemplatesAsync(DateTime asOfUtc, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<RecurringTransactionTemplate>)_items.Where(x => x.IsActive && x.NextDueDate <= asOfUtc).ToList());
    }
}
