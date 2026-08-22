using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class InvoiceLineItemRepository : BaseRepository<InvoiceLineItem>, IInvoiceLineItemRepository
{
    public InvoiceLineItemRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<InvoiceLineItem>> GetByInvoiceIdAsync(long invoiceId, CancellationToken cancellationToken = default)
    {
        return await DbContext.InvoiceLineItems
            .AsNoTracking()
            .Where(x => x.InvoiceId == invoiceId)
            .ToListAsync(cancellationToken);
    }

    public void DeleteRange(IEnumerable<InvoiceLineItem> entities)
    {
        DbSet.RemoveRange(entities);
    }
}
