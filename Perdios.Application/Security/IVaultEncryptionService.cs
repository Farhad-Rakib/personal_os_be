namespace Perdios.Application.Security;

/// <summary>
/// The vault-aware encrypt/decrypt surface every feature module that
/// stores a vault-gated field (card numbers, PINs, passwords, bank
/// account numbers) should depend on. Throws
/// <see cref="Perdios.Application.Common.Exceptions.VaultLockedException"/>
/// when the caller's vault isn't currently unlocked.
/// </summary>
public interface IVaultEncryptionService
{
    Task<string> EncryptAsync(long userId, string plaintext, CancellationToken cancellationToken = default);

    /// <summary>
    /// Decrypts a vault-gated field and records the reveal in the vault
    /// audit log. <paramref name="entityType"/>/<paramref name="entityId"/>
    /// identify the record being revealed (e.g. "Card", 42) so the audit
    /// trail is meaningful.
    /// </summary>
    Task<string> DecryptAsync(long userId, string ciphertext, string entityType, long entityId, CancellationToken cancellationToken = default);
}
