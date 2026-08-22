namespace Perdios.Application.PropertyDocuments.Dtos;

public sealed record UpdatePropertyDocumentRequestDto(
    string Title,
    string Category,
    string? IssuingAuthority,
    DateTime? IssueDate,
    DateTime? ExpiryDate,
    string? Notes);
