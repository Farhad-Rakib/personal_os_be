namespace Perdios.Application.Invoices.Dtos;

public sealed record CreateInvoiceLineItemRequestDto(string Description, decimal Quantity, decimal UnitPrice);
