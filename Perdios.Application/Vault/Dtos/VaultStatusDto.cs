namespace Perdios.Application.Vault.Dtos;

public sealed record VaultStatusDto(bool IsSetUp, bool IsUnlocked, DateTime? ExpiresAt);
