using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class AboutPageContentRepository : BaseRepository<AboutPageContent>, IAboutPageContentRepository
{
    public AboutPageContentRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<AboutPageContent?> GetAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(cancellationToken);
    }
}
