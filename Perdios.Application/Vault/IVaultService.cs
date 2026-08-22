using Perdios.Application.Vault.Dtos;

namespace Perdios.Application.Vault;

public interface IVaultService
{
    Task<VaultStatusDto> GetStatusAsync(long userId, CancellationToken cancellationToken = default);

    Task<VaultUnlockResultDto> SetupAsync(long userId, VaultSetupRequestDto request, CancellationToken cancellationToken = default);

    Task<VaultUnlockResultDto> UnlockAsync(long userId, VaultUnlockRequestDto request, CancellationToken cancellationToken = default);

    Task LockAsync(long userId, CancellationToken cancellationToken = default);

    Task<VaultUnlockResultDto> ChangePinAsync(long userId, VaultChangePinRequestDto request, CancellationToken cancellationToken = default);
}
