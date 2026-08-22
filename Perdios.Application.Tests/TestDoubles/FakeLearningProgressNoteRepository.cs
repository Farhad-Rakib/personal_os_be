using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeLearningProgressNoteRepository : ILearningProgressNoteRepository
{
    private readonly List<LearningProgressNote> _items = new();

    public Task<LearningProgressNote> AddAsync(LearningProgressNote entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        entity.CreatedAt = DateTime.UtcNow.AddMilliseconds(_items.Count);
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<LearningProgressNote?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<LearningProgressNote>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<LearningProgressNote>)_items.ToList());
    }

    public void Update(LearningProgressNote entity)
    {
    }

    public void Delete(LearningProgressNote entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<LearningProgressNote>> GetByLearningItemIdAsync(long learningItemId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<LearningProgressNote>)_items
            .Where(x => x.LearningItemId == learningItemId)
            .OrderBy(x => x.CreatedAt)
            .ToList());
    }
}
