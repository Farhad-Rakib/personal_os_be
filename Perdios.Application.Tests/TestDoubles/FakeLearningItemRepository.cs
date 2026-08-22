using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeLearningItemRepository : ILearningItemRepository
{
    private readonly List<LearningItem> _items = new();

    public Task<LearningItem> AddAsync(LearningItem entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<LearningItem?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<LearningItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<LearningItem>)_items.ToList());
    }

    public void Update(LearningItem entity)
    {
    }

    public void Delete(LearningItem entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<LearningItem>> GetAllByUserIdAsync(long userId, string? status, string? type, CancellationToken cancellationToken = default)
    {
        var query = _items.Where(x => x.UserId == userId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(type)) query = query.Where(x => x.Type == type);
        return Task.FromResult((IReadOnlyList<LearningItem>)query.ToList());
    }

    public Task<LearningItem?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }
}
