using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IVaultSettingsRepository : IRepository<VaultSettings>
{
    Task<VaultSettings?> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default);
}
