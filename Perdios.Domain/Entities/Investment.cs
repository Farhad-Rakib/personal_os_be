namespace Perdios.Domain.Entities;

public sealed class Investment : BaseEntity
{
    public long UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string InstitutionName { get; set; } = string.Empty;
    public string? AccountOrCertificateNumber { get; set; }
    public decimal? PrincipalAmount { get; set; }
    public decimal? InterestRate { get; set; }
    public decimal? MaturityValue { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime? MaturityDate { get; set; }
    public decimal? Quantity { get; set; }
    public decimal? CurrentUnitPrice { get; set; }
    public string? Notes { get; set; }
}
