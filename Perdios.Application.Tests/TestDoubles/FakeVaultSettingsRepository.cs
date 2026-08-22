using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeVaultSettingsRepository : IVaultSettingsRepository
{
    private readonly List<VaultSettings> _items = new();

    public Task<VaultSettings> AddAsync(VaultSettings entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<VaultSettings?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<VaultSettings>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<VaultSettings>)_items.ToList());
    }

    public void Update(VaultSettings entity)
    {
        // Reference type already mutated in place by the caller; nothing to do.
    }

    public void Delete(VaultSettings entity)
    {
        _items.Remove(entity);
    }

    public Task<VaultSettings?> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.UserId == userId));
    }
}
