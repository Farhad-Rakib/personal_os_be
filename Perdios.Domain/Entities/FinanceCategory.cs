namespace Perdios.Domain.Entities;

public sealed class FinanceCategory : BaseEntity
{
    public long UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
