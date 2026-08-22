using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeInvoiceLineItemRepository : IInvoiceLineItemRepository
{
    private readonly List<InvoiceLineItem> _items = new();

    public Task<InvoiceLineItem> AddAsync(InvoiceLineItem entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<InvoiceLineItem?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<InvoiceLineItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<InvoiceLineItem>)_items.ToList());
    }

    public void Update(InvoiceLineItem entity)
    {
    }

    public void Delete(InvoiceLineItem entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<InvoiceLineItem>> GetByInvoiceIdAsync(long invoiceId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<InvoiceLineItem>)_items.Where(x => x.InvoiceId == invoiceId).ToList());
    }

    public void DeleteRange(IEnumerable<InvoiceLineItem> entities)
    {
        foreach (var entity in entities.ToList())
        {
            _items.Remove(entity);
        }
    }
}
