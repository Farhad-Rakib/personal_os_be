namespace Perdios.Application.PropertyDocuments.Dtos;

public sealed record PropertyDocumentDto(
    long Id,
    string Title,
    string Category,
    string? IssuingAuthority,
    DateTime? IssueDate,
    DateTime? ExpiryDate,
    string? Notes,
    bool IsExpiringSoon,
    IReadOnlyList<DocumentAttachmentDto> Attachments);
