namespace Perdios.Domain.Entities;

public sealed class RecurringTransactionTemplate : BaseEntity
{
    public long UserId { get; set; }
    public long FinanceCategoryId { get; set; }
    public long? BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Frequency { get; set; } = string.Empty;
    public DateTime NextDueDate { get; set; }
    public bool IsActive { get; set; } = true;

    public FinanceCategory FinanceCategory { get; set; } = null!;
}
