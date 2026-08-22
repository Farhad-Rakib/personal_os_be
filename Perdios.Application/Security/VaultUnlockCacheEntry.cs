namespace Perdios.Application.Security;

/// <summary>
/// What's stored in the app cache under <see cref="VaultCacheKeys.UnlockedKey"/>
/// while a user's vault is unlocked. Carrying <see cref="ExpiresAtUtc"/>
/// alongside the key lets <c>GET /Vault/status</c> report a real
/// countdown without needing cache-provider-specific TTL introspection.
/// </summary>
public sealed record VaultUnlockCacheEntry(byte[] Key, DateTime ExpiresAtUtc);
