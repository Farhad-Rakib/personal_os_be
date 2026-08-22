namespace Perdios.Domain.Entities;

public sealed class FinanceTransaction : BaseEntity
{
    public long UserId { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public long FinanceCategoryId { get; set; }
    public long? BankAccountId { get; set; }
    public string? Description { get; set; }
    public long? RecurringTemplateId { get; set; }

    public FinanceCategory FinanceCategory { get; set; } = null!;
}
