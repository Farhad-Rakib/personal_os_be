using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakePasswordEntryRepository : IPasswordEntryRepository
{
    private readonly List<PasswordEntry> _items = new();

    public Task<PasswordEntry> AddAsync(PasswordEntry entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<PasswordEntry?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<PasswordEntry>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<PasswordEntry>)_items.ToList());
    }

    public void Update(PasswordEntry entity)
    {
    }

    public void Delete(PasswordEntry entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<PasswordEntry>> SearchAsync(long userId, string? search, string? category, CancellationToken cancellationToken = default)
    {
        var query = _items.Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.SiteName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (x.Url != null && x.Url.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                x.Username.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category == category);
        }

        return Task.FromResult((IReadOnlyList<PasswordEntry>)query.ToList());
    }

    public Task<PasswordEntry?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }
}
