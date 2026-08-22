using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeClientRepository : IClientRepository
{
    private readonly List<Client> _items = new();
    public HashSet<long> InUseClientIds { get; } = new();

    public Task<Client> AddAsync(Client entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Client?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Client>)_items.ToList());
    }

    public void Update(Client entity)
    {
    }

    public void Delete(Client entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<Client>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Client>)_items.Where(x => x.UserId == userId).ToList());
    }

    public Task<Client?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }

    public Task<bool> IsInUseAsync(long clientId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(InUseClientIds.Contains(clientId));
    }
}
