using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class FinanceTransactionRepository : BaseRepository<FinanceTransaction>, IFinanceTransactionRepository
{
    public FinanceTransactionRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<FinanceTransaction>> GetAllByUserIdAsync(
        long userId, DateTime? from, DateTime? to, long? categoryId, string? type, CancellationToken cancellationToken = default)
    {
        var query = DbContext.FinanceTransactions
            .AsNoTracking()
            .Include(x => x.FinanceCategory)
            .Where(x => x.UserId == userId);

        if (from.HasValue)
            query = query.Where(x => x.Date >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.Date <= to.Value);

        if (categoryId.HasValue)
            query = query.Where(x => x.FinanceCategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(x => x.Type == type);

        return await query.OrderByDescending(x => x.Date).ToListAsync(cancellationToken);
    }

    public async Task<FinanceTransaction?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(x => x.FinanceCategory)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }
}
