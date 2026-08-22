using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class LearningItemRepository : BaseRepository<LearningItem>, ILearningItemRepository
{
    public LearningItemRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<LearningItem>> GetAllByUserIdAsync(long userId, string? status, string? type, CancellationToken cancellationToken = default)
    {
        var query = DbContext.LearningItems.AsNoTracking().Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(x => x.Type == type);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<LearningItem?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }
}
