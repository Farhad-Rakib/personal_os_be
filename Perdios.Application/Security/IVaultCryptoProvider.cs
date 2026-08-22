namespace Perdios.Application.Security;

/// <summary>
/// Low-level, stateless PIN-derived AES-GCM crypto primitives. Not aware
/// of "who is unlocked" — <see cref="IVaultEncryptionService"/> is the
/// user/session-aware wrapper other feature modules should call instead.
/// </summary>
public interface IVaultCryptoProvider
{
    byte[] GenerateSalt();

    byte[] DeriveKey(string pin, byte[] salt, int iterations);

    string Encrypt(byte[] key, string plaintext);

    string Decrypt(byte[] key, string ciphertext);
}
