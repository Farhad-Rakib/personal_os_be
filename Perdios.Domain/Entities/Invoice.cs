namespace Perdios.Domain.Entities;

public sealed class Invoice : BaseEntity
{
    public long UserId { get; set; }
    public long ClientId { get; set; }
    public long? ProjectId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }
    public long? LinkedFinanceTransactionId { get; set; }

    public Client Client { get; set; } = null!;
    public ICollection<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();
}
