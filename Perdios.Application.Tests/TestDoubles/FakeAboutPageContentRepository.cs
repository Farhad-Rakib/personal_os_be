using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeAboutPageContentRepository : IAboutPageContentRepository
{
    private AboutPageContent? _content;

    public Task<AboutPageContent> AddAsync(AboutPageContent entity, CancellationToken cancellationToken = default)
    {
        entity.Id = 1;
        _content = entity;
        return Task.FromResult(entity);
    }

    public Task<AboutPageContent?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_content?.Id == id ? _content : null);
    }

    public Task<IReadOnlyList<AboutPageContent>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<AboutPageContent>)(_content is null ? [] : new List<AboutPageContent> { _content }));
    }

    public void Update(AboutPageContent entity)
    {
    }

    public void Delete(AboutPageContent entity)
    {
        _content = null;
    }

    public Task<AboutPageContent?> GetAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_content);
    }
}
