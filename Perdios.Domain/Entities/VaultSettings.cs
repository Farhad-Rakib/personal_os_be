namespace Perdios.Domain.Entities;

public sealed class VaultSettings : BaseEntity
{
    public long UserId { get; set; }
    public string Salt { get; set; } = string.Empty;
    public int Iterations { get; set; }
    public string CanaryCiphertext { get; set; } = string.Empty;
}
