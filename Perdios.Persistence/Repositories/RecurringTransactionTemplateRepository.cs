using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class RecurringTransactionTemplateRepository : BaseRepository<RecurringTransactionTemplate>, IRecurringTransactionTemplateRepository
{
    public RecurringTransactionTemplateRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<RecurringTransactionTemplate>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await DbContext.RecurringTransactionTemplates
            .AsNoTracking()
            .Include(x => x.FinanceCategory)
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<RecurringTransactionTemplate?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(x => x.FinanceCategory)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<RecurringTransactionTemplate>> GetDueTemplatesAsync(DateTime asOfUtc, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(x => x.IsActive && x.NextDueDate <= asOfUtc)
            .ToListAsync(cancellationToken);
    }
}
