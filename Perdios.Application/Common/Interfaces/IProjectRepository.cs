using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<IReadOnlyList<Project>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<Project?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
