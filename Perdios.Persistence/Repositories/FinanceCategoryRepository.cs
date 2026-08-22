using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class FinanceCategoryRepository : BaseRepository<FinanceCategory>, IFinanceCategoryRepository
{
    public FinanceCategoryRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<FinanceCategory>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await DbContext.FinanceCategories
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<FinanceCategory?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public async Task<bool> IsInUseAsync(long categoryId, CancellationToken cancellationToken = default)
    {
        var hasTransactions = await DbContext.FinanceTransactions.AnyAsync(x => x.FinanceCategoryId == categoryId, cancellationToken);
        if (hasTransactions)
            return true;

        return await DbContext.RecurringTransactionTemplates.AnyAsync(x => x.FinanceCategoryId == categoryId, cancellationToken);
    }
}
