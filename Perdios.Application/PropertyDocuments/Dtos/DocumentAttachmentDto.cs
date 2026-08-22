namespace Perdios.Application.PropertyDocuments.Dtos;

public sealed record DocumentAttachmentDto(
    long Id,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    DateTime CreatedAt);
