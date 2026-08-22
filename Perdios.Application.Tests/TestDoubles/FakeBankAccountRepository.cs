using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeBankAccountRepository : IBankAccountRepository
{
    private readonly List<BankAccount> _items = new();

    public Task<BankAccount> AddAsync(BankAccount entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<BankAccount?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<BankAccount>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<BankAccount>)_items.ToList());
    }

    public void Update(BankAccount entity)
    {
    }

    public void Delete(BankAccount entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<BankAccount>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<BankAccount>)_items.Where(x => x.UserId == userId).ToList());
    }

    public Task<BankAccount?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }
}
