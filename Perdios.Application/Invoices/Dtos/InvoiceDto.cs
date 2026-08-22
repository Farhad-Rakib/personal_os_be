namespace Perdios.Application.Invoices.Dtos;

public sealed record InvoiceDto(
    long Id,
    long ClientId,
    string ClientName,
    long? ProjectId,
    string InvoiceNumber,
    DateTime IssueDate,
    DateTime DueDate,
    string Status,
    decimal Subtotal,
    decimal Total,
    long? LinkedFinanceTransactionId,
    bool IsOverdue,
    IReadOnlyList<InvoiceLineItemDto> LineItems);
