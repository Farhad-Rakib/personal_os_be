using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IClientRepository : IRepository<Client>
{
    Task<IReadOnlyList<Client>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<Client?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
    Task<bool> IsInUseAsync(long clientId, CancellationToken cancellationToken = default);
}
