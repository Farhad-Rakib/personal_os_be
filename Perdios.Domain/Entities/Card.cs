namespace Perdios.Domain.Entities;

public sealed class Card : BaseEntity
{
    public long UserId { get; set; }
    public long? BankAccountId { get; set; }
    public string CardNetwork { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public string CardNumberEncrypted { get; set; } = string.Empty;
    public string CardNumberLast4 { get; set; } = string.Empty;
    public string PinEncrypted { get; set; } = string.Empty;
    public string CvvEncrypted { get; set; } = string.Empty;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public string CardholderName { get; set; } = string.Empty;
    public decimal? CreditLimit { get; set; }
    public int? BillingCycleDay { get; set; }
    public string? Notes { get; set; }

    public BankAccount? BankAccount { get; set; }
}
