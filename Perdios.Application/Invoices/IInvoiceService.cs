using Perdios.Application.Invoices.Dtos;

namespace Perdios.Application.Invoices;

public interface IInvoiceService
{
    Task<IReadOnlyList<InvoiceDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<InvoiceDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<InvoiceDto> CreateAsync(long userId, CreateInvoiceRequestDto request, CancellationToken cancellationToken = default);
    Task<InvoiceDto> UpdateAsync(long userId, long id, UpdateInvoiceRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<InvoiceDto> MarkPaidAsync(long userId, long id, MarkPaidRequestDto request, CancellationToken cancellationToken = default);
    Task<byte[]> GeneratePdfAsync(long userId, long id, CancellationToken cancellationToken = default);
}
