using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class ClientRepository : BaseRepository<Client>, IClientRepository
{
    public ClientRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Client>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Clients.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
    }

    public async Task<Client?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public async Task<bool> IsInUseAsync(long clientId, CancellationToken cancellationToken = default)
    {
        var hasProjects = await DbContext.Projects.AnyAsync(x => x.ClientId == clientId, cancellationToken);
        if (hasProjects)
            return true;

        return await DbContext.Invoices.AnyAsync(x => x.ClientId == clientId, cancellationToken);
    }
}
