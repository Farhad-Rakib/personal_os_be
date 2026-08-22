namespace Perdios.Domain.Entities;

public sealed class BankAccountBalanceHistory : BaseEntity
{
    public long BankAccountId { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal NewBalance { get; set; }
    public string? Note { get; set; }

    public BankAccount BankAccount { get; set; } = null!;
}
