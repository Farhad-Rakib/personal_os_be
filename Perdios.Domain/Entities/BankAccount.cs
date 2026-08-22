namespace Perdios.Domain.Entities;

public sealed class BankAccount : BaseEntity
{
    public long UserId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string AccountNumberEncrypted { get; set; } = string.Empty;
    public string AccountNumberLast4 { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public string? Notes { get; set; }

    public ICollection<BankAccountBalanceHistory> BalanceHistory { get; set; } = new List<BankAccountBalanceHistory>();
    public ICollection<Card> Cards { get; set; } = new List<Card>();
}
