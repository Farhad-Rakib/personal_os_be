using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IInvoiceLineItemRepository : IRepository<InvoiceLineItem>
{
    Task<IReadOnlyList<InvoiceLineItem>> GetByInvoiceIdAsync(long invoiceId, CancellationToken cancellationToken = default);
    void DeleteRange(IEnumerable<InvoiceLineItem> entities);
}
