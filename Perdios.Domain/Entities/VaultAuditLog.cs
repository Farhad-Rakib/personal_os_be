namespace Perdios.Domain.Entities;

public sealed class VaultAuditLog : BaseEntity
{
    public long UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? EntityType { get; set; }
    public long? EntityId { get; set; }
}
