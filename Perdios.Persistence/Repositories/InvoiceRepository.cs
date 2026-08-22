using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class InvoiceRepository : BaseRepository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Invoice>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Invoices
            .AsNoTracking()
            .Include(x => x.Client)
            .Include(x => x.LineItems)
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Invoice?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(x => x.Client)
            .Include(x => x.LineItems)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public async Task<bool> IsInvoiceNumberTakenAsync(long userId, string invoiceNumber, long? excludeInvoiceId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Invoices.AnyAsync(
            x => x.UserId == userId && x.InvoiceNumber == invoiceNumber && x.Id != (excludeInvoiceId ?? 0),
            cancellationToken);
    }
}
