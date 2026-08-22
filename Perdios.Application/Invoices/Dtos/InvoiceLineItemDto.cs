namespace Perdios.Application.Invoices.Dtos;

public sealed record InvoiceLineItemDto(long Id, string Description, decimal Quantity, decimal UnitPrice, decimal LineTotal);
