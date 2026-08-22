namespace Perdios.Application.Security;

internal static class VaultConstants
{
    /// <summary>
    /// Fixed plaintext encrypted at vault setup under the derived key.
    /// Successfully decrypting it back to this exact string (AES-GCM's
    /// authentication tag verifies this) is how a submitted PIN is
    /// confirmed correct, without storing a separate PIN hash.
    /// </summary>
    public const string CanaryPlaintext = "perdios-vault-ok-v1";
}
