using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeNotificationRepository : INotificationRepository
{
    private readonly List<Notification> _items = new();

    public Task<Notification> AddAsync(Notification entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Notification?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<Notification>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Notification>)_items.ToList());
    }

    public void Update(Notification entity)
    {
    }

    public void Delete(Notification entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<Notification>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Notification>)_items.Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAt).ToList());
    }

    public Task<Notification?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }
}
