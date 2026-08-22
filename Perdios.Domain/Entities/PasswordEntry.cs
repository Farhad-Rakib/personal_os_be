namespace Perdios.Domain.Entities;

public sealed class PasswordEntry : BaseEntity
{
    public long UserId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordEncrypted { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Notes { get; set; }
    public DateTime? LastChangedAt { get; set; }
}
