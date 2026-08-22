using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class BankAccountBalanceHistoryRepository : BaseRepository<BankAccountBalanceHistory>, IBankAccountBalanceHistoryRepository
{
    public BankAccountBalanceHistoryRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<BankAccountBalanceHistory>> GetByBankAccountIdAsync(long bankAccountId, CancellationToken cancellationToken = default)
    {
        return await DbContext.BankAccountBalanceHistories
            .AsNoTracking()
            .Where(x => x.BankAccountId == bankAccountId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
