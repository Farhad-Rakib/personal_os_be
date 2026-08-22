using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IDocumentAttachmentRepository : IRepository<DocumentAttachment>
{
    Task<DocumentAttachment?> GetByIdForDocumentAsync(long attachmentId, long propertyDocumentId, CancellationToken cancellationToken = default);
}
