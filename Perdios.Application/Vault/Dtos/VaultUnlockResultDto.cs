namespace Perdios.Application.Vault.Dtos;

public sealed record VaultUnlockResultDto(bool IsUnlocked, DateTime ExpiresAt);
