using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class AttentionCheckLogRepository : BaseRepository<AttentionCheckLog>, IAttentionCheckLogRepository
{
    public AttentionCheckLogRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<bool> TryLogAsync(long userId, string sourceType, long sourceId, DateTime dueDate, CancellationToken cancellationToken = default)
    {
        var alreadyLogged = await DbContext.AttentionCheckLogs
            .AsNoTracking()
            .AnyAsync(x => x.UserId == userId && x.SourceType == sourceType && x.SourceId == sourceId && x.DueDate == dueDate, cancellationToken);

        if (alreadyLogged)
            return false;

        var log = new AttentionCheckLog { UserId = userId, SourceType = sourceType, SourceId = sourceId, DueDate = dueDate };
        await DbSet.AddAsync(log, cancellationToken);

        try
        {
            await DbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            DbContext.Entry(log).State = EntityState.Detached;
            return false;
        }
    }
}
