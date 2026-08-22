using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeAttentionCheckLogRepository : IAttentionCheckLogRepository
{
    private readonly List<AttentionCheckLog> _items = new();

    public Task<AttentionCheckLog> AddAsync(AttentionCheckLog entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<AttentionCheckLog?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<AttentionCheckLog>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<AttentionCheckLog>)_items.ToList());
    }

    public void Update(AttentionCheckLog entity)
    {
    }

    public void Delete(AttentionCheckLog entity)
    {
        _items.Remove(entity);
    }

    public Task<bool> TryLogAsync(long userId, string sourceType, long sourceId, DateTime dueDate, CancellationToken cancellationToken = default)
    {
        var alreadyLogged = _items.Any(x => x.UserId == userId && x.SourceType == sourceType && x.SourceId == sourceId && x.DueDate == dueDate);
        if (alreadyLogged)
            return Task.FromResult(false);

        _items.Add(new AttentionCheckLog { Id = _items.Count + 1, UserId = userId, SourceType = sourceType, SourceId = sourceId, DueDate = dueDate });
        return Task.FromResult(true);
    }
}
