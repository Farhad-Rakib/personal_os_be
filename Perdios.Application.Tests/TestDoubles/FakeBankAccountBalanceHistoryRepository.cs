using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeBankAccountBalanceHistoryRepository : IBankAccountBalanceHistoryRepository
{
    private readonly List<BankAccountBalanceHistory> _items = new();

    public Task<BankAccountBalanceHistory> AddAsync(BankAccountBalanceHistory entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<BankAccountBalanceHistory?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<BankAccountBalanceHistory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<BankAccountBalanceHistory>)_items.ToList());
    }

    public void Update(BankAccountBalanceHistory entity)
    {
    }

    public void Delete(BankAccountBalanceHistory entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<BankAccountBalanceHistory>> GetByBankAccountIdAsync(long bankAccountId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<BankAccountBalanceHistory>)_items.Where(x => x.BankAccountId == bankAccountId).ToList());
    }
}
