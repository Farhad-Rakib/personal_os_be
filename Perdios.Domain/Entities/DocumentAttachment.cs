namespace Perdios.Domain.Entities;

public sealed class DocumentAttachment : BaseEntity
{
    public long PropertyDocumentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string StoragePath { get; set; } = string.Empty;

    public PropertyDocument PropertyDocument { get; set; } = null!;
}
