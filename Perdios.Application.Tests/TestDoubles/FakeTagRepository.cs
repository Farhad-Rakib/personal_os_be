using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeTagRepository : ITagRepository
{
    private readonly List<Tag> _items = new();

    public Task<Tag> AddAsync(Tag entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Tag?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Tag>)_items.ToList());
    }

    public void Update(Tag entity)
    {
    }

    public void Delete(Tag entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<Tag>> GetOrCreateManyAsync(IEnumerable<string> names, CancellationToken cancellationToken = default)
    {
        var normalizedNames = names.Select(n => n.Trim()).Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var result = new List<Tag>();

        foreach (var name in normalizedNames)
        {
            var existing = _items.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                result.Add(existing);
                continue;
            }

            var tag = new Tag { Id = _items.Count + 1, Name = name };
            _items.Add(tag);
            result.Add(tag);
        }

        return Task.FromResult((IReadOnlyList<Tag>)result);
    }
}
