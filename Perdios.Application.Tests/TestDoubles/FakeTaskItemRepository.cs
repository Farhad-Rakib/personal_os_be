using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeTaskItemRepository : ITaskItemRepository
{
    private readonly List<TaskItem> _items = new();

    public Task<TaskItem> AddAsync(TaskItem entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<TaskItem?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<TaskItem>)_items.ToList());
    }

    public void Update(TaskItem entity)
    {
    }

    public void Delete(TaskItem entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<TaskItem>> GetAllByUserIdAsync(
        long userId, string? status, string? priority, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var query = _items.Where(x => x.UserId == userId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(priority)) query = query.Where(x => x.Priority == priority);
        if (from.HasValue) query = query.Where(x => x.DueDate != null && x.DueDate >= from.Value);
        if (to.HasValue) query = query.Where(x => x.DueDate != null && x.DueDate <= to.Value);
        return Task.FromResult((IReadOnlyList<TaskItem>)query.OrderBy(x => x.DueDate).ToList());
    }

    public Task<TaskItem?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }
}
