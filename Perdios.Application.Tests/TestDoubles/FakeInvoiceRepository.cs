using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeInvoiceRepository : IInvoiceRepository
{
    private readonly List<Invoice> _items = new();

    public Task<Invoice> AddAsync(Invoice entity, CancellationToken cancellationToken = default)
    {
        entity.Id = _items.Count + 1;
        foreach (var lineItem in entity.LineItems)
        {
            lineItem.InvoiceId = entity.Id;
        }
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Invoice?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<Invoice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Invoice>)_items.ToList());
    }

    public void Update(Invoice entity)
    {
        foreach (var lineItem in entity.LineItems)
        {
            lineItem.InvoiceId = entity.Id;
        }
    }

    public void Delete(Invoice entity)
    {
        _items.Remove(entity);
    }

    public Task<IReadOnlyList<Invoice>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<Invoice>)_items.Where(x => x.UserId == userId).ToList());
    }

    public Task<Invoice?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(x => x.Id == id && x.UserId == userId));
    }

    public Task<bool> IsInvoiceNumberTakenAsync(long userId, string invoiceNumber, long? excludeInvoiceId, CancellationToken cancellationToken = default)
    {
        var taken = _items.Any(x => x.UserId == userId && x.InvoiceNumber == invoiceNumber && x.Id != (excludeInvoiceId ?? 0));
        return Task.FromResult(taken);
    }
}
