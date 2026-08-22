using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class PortfolioProjectRepository : BaseRepository<PortfolioProject>, IPortfolioProjectRepository
{
    public PortfolioProjectRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<PortfolioProject>> GetAllOrderedAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.PortfolioProjects
            .AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync(cancellationToken);
    }
}
