using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

/// <summary>
/// Optionally wired to a <see cref="FakeDocumentAttachmentRepository"/> so
/// reads refresh each document's <c>Attachments</c> from it, mirroring the
/// real <c>PropertyDocumentRepository</c>'s <c>.Include(x => x.Attachments)</c>
/// on every fresh query — without this, the two fakes are disconnected
/// in-memory stores and a document's <c>Attachments</c> would never reflect
/// attachments added after the document itself was created.
/// </summary>
public sealed class FakePropertyDocumentRepository : IPropertyDocumentRepository
{
    private readonly List<PropertyDocument> _items = new();
    private readonly FakeDocumentAttachmentRepository? _attachmentRepository;

    public FakePropertyDocumentRepository(FakeDocumentAttachmentRepository? attachmentRepository = null)
    {
        _attachmentRepository = attachmentRepository;
    }

    private PropertyDocument? WithFreshAttachments(PropertyDocument? document)
    {
        if (document is not null && _attachmentRepository is not null)
        {
            document.Attachments = _attachmentRepository.Items.Where(a => a.PropertyDocumentId == document.Id).ToList();
        }
        return document;
    }

    public Task<PropertyDocument> AddAsync(PropertyDocument entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<PropertyDocument?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<PropertyDocument>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<PropertyDocument>)_items.ToList());
    }

    public void Update(PropertyDocument entity)
    {
    }

    public void Delete(PropertyDocument entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<PropertyDocument>> GetAllByUserIdAsync(long userId, string? category, CancellationToken cancellationToken = default)
    {
        var query = _items.Where(x => x.UserId == userId);
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category == category);
        }
        foreach (var document in query)
        {
            WithFreshAttachments(document);
        }
        return Task.FromResult((IReadOnlyList<PropertyDocument>)query.ToList());
    }

    public Task<PropertyDocument?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(WithFreshAttachments(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId)));
    }
}
