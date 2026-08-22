namespace Perdios.Application.Invoices.Dtos;

public sealed record UpdateInvoiceRequestDto(
    long ClientId,
    long? ProjectId,
    string InvoiceNumber,
    DateTime IssueDate,
    DateTime DueDate,
    string Status,
    IReadOnlyList<CreateInvoiceLineItemRequestDto> LineItems);
