using System.Security.Cryptography;
using System.Text;
using Perdios.Application.Security;

namespace Perdios.Infrastructure.Security;

/// <summary>
/// AES-256-GCM with a PBKDF2 (HMAC-SHA256)-derived key. BCL-only, no
/// external crypto dependency. Ciphertext layout is
/// [12-byte nonce][16-byte tag][ciphertext], base64-encoded.
/// </summary>
public sealed class VaultCryptoProvider : IVaultCryptoProvider
{
    private const int SaltSizeBytes = 16;
    private const int KeySizeBytes = 32;
    private const int NonceSizeBytes = 12;
    private const int TagSizeBytes = 16;

    public byte[] GenerateSalt()
    {
        return RandomNumberGenerator.GetBytes(SaltSizeBytes);
    }

    public byte[] DeriveKey(string pin, byte[] salt, int iterations)
    {
        return Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(pin), salt, iterations, HashAlgorithmName.SHA256, KeySizeBytes);
    }

    public string Encrypt(byte[] key, string plaintext)
    {
        var nonce = RandomNumberGenerator.GetBytes(NonceSizeBytes);
        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        var ciphertextBytes = new byte[plaintextBytes.Length];
        var tag = new byte[TagSizeBytes];

        using (var aesGcm = new AesGcm(key, TagSizeBytes))
        {
            aesGcm.Encrypt(nonce, plaintextBytes, ciphertextBytes, tag);
        }

        var packed = new byte[NonceSizeBytes + TagSizeBytes + ciphertextBytes.Length];
        Buffer.BlockCopy(nonce, 0, packed, 0, NonceSizeBytes);
        Buffer.BlockCopy(tag, 0, packed, NonceSizeBytes, TagSizeBytes);
        Buffer.BlockCopy(ciphertextBytes, 0, packed, NonceSizeBytes + TagSizeBytes, ciphertextBytes.Length);

        return Convert.ToBase64String(packed);
    }

    public string Decrypt(byte[] key, string ciphertext)
    {
        var packed = Convert.FromBase64String(ciphertext);
        if (packed.Length < NonceSizeBytes + TagSizeBytes)
            throw new CryptographicException("Ciphertext is too short to be valid.");

        var nonce = packed.AsSpan(0, NonceSizeBytes).ToArray();
        var tag = packed.AsSpan(NonceSizeBytes, TagSizeBytes).ToArray();
        var ciphertextBytes = packed.AsSpan(NonceSizeBytes + TagSizeBytes).ToArray();
        var plaintextBytes = new byte[ciphertextBytes.Length];

        using (var aesGcm = new AesGcm(key, TagSizeBytes))
        {
            aesGcm.Decrypt(nonce, ciphertextBytes, tag, plaintextBytes);
        }

        return Encoding.UTF8.GetString(plaintextBytes);
    }
}
