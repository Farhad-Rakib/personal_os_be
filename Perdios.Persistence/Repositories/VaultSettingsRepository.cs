using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class VaultSettingsRepository : BaseRepository<VaultSettings>, IVaultSettingsRepository
{
    public VaultSettingsRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<VaultSettings?> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }
}
