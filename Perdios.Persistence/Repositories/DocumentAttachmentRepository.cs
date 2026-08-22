using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class DocumentAttachmentRepository : BaseRepository<DocumentAttachment>, IDocumentAttachmentRepository
{
    public DocumentAttachmentRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<DocumentAttachment?> GetByIdForDocumentAsync(long attachmentId, long propertyDocumentId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(
            x => x.Id == attachmentId && x.PropertyDocumentId == propertyDocumentId,
            cancellationToken);
    }
}
