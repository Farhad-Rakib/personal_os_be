using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class PropertyDocumentRepository : BaseRepository<PropertyDocument>, IPropertyDocumentRepository
{
    public PropertyDocumentRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<PropertyDocument>> GetAllByUserIdAsync(long userId, string? category, CancellationToken cancellationToken = default)
    {
        var query = DbContext.PropertyDocuments
            .AsNoTracking()
            .Include(x => x.Attachments)
            .Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category == category);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<PropertyDocument?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(x => x.Attachments)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }
}
