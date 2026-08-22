namespace Perdios.Domain.Entities;

public sealed class Project : BaseEntity
{
    public long UserId { get; set; }
    public long ClientId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string RateType { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public string Status { get; set; } = string.Empty;

    public Client Client { get; set; } = null!;
}
