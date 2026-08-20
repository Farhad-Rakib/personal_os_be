using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IPermissionRepository : IRepository<Permission>
{
    Task<IReadOnlyList<string>> GetPermissionNamesForUserAsync(long userId, CancellationToken cancellationToken = default);
    Task<Permission?> GetByNameAsync(string permissionName, CancellationToken cancellationToken = default);
}
