namespace Perdios.Application.PropertyDocuments.Dtos;

public sealed record CreatePropertyDocumentRequestDto(
    string Title,
    string Category,
    string? IssuingAuthority,
    DateTime? IssueDate,
    DateTime? ExpiryDate,
    string? Notes);
