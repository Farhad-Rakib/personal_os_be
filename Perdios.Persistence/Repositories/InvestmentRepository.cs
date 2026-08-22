using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class InvestmentRepository : BaseRepository<Investment>, IInvestmentRepository
{
    public InvestmentRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Investment>> GetAllByUserIdAsync(long userId, string? type, CancellationToken cancellationToken = default)
    {
        var query = DbContext.Investments.AsNoTracking().Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(x => x.Type == type);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Investment?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }
}
