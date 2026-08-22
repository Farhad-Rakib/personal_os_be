using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class VaultAuditLogRepository : BaseRepository<VaultAuditLog>, IVaultAuditLogRepository
{
    public VaultAuditLogRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }
}
