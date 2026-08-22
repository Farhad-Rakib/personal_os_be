using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class SkillCategoryRepository : BaseRepository<SkillCategory>, ISkillCategoryRepository
{
    public SkillCategoryRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<SkillCategory>> GetAllOrderedAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking().OrderBy(x => x.DisplayOrder).ToListAsync(cancellationToken);
    }
}
