using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<IReadOnlyList<Invoice>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<Invoice?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
    Task<bool> IsInvoiceNumberTakenAsync(long userId, string invoiceNumber, long? excludeInvoiceId, CancellationToken cancellationToken = default);
}
