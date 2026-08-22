using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class CvProfileRepository : BaseRepository<CvProfile>, ICvProfileRepository
{
    public CvProfileRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<CvProfile?> GetAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(cancellationToken);
    }
}
