using Perdios.Application.PropertyDocuments.Dtos;

namespace Perdios.Application.PropertyDocuments;

public interface IPropertyDocumentService
{
    Task<IReadOnlyList<PropertyDocumentDto>> GetAllAsync(long userId, string? category, CancellationToken cancellationToken = default);
    Task<PropertyDocumentDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<PropertyDocumentDto> CreateAsync(long userId, CreatePropertyDocumentRequestDto request, CancellationToken cancellationToken = default);
    Task<PropertyDocumentDto> UpdateAsync(long userId, long id, UpdatePropertyDocumentRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);

    Task<DocumentAttachmentDto> UploadAttachmentAsync(
        long userId, long documentId, Stream content, string fileName, string contentType, long fileSizeBytes, CancellationToken cancellationToken = default);

    Task<(Stream Content, string FileName, string ContentType)> DownloadAttachmentAsync(
        long userId, long documentId, long attachmentId, CancellationToken cancellationToken = default);

    Task DeleteAttachmentAsync(long userId, long documentId, long attachmentId, CancellationToken cancellationToken = default);
}
