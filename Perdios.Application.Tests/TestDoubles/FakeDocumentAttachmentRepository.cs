using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeDocumentAttachmentRepository : IDocumentAttachmentRepository
{
    private readonly List<DocumentAttachment> _items = new();

    public IReadOnlyList<DocumentAttachment> Items => _items;

    public Task<DocumentAttachment> AddAsync(DocumentAttachment entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<DocumentAttachment?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<DocumentAttachment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<DocumentAttachment>)_items.ToList());
    }

    public void Update(DocumentAttachment entity)
    {
    }

    public void Delete(DocumentAttachment entity)
    {
        _items.Remove(entity);
    }

    public Task<DocumentAttachment?> GetByIdForDocumentAsync(long attachmentId, long propertyDocumentId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == attachmentId && x.PropertyDocumentId == propertyDocumentId));
    }
}
