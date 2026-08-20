using Perdios.Application.Permissions.Dtos;

namespace Perdios.Application.Permissions;

public interface IPermissionCache
{
    Task<IReadOnlyList<PermissionDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SetAllAsync(IReadOnlyList<PermissionDto> permissions, TimeSpan ttl, CancellationToken cancellationToken = default);
    Task RemoveAllAsync(CancellationToken cancellationToken = default);
}
