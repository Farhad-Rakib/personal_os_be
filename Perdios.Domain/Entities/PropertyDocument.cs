namespace Perdios.Domain.Entities;

public sealed class PropertyDocument : BaseEntity
{
    public long UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? IssuingAuthority { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? Notes { get; set; }

    public ICollection<DocumentAttachment> Attachments { get; set; } = new List<DocumentAttachment>();
}
