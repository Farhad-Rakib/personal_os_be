using System.Security.Cryptography;
using Perdios.Infrastructure.Security;

namespace Perdios.Application.Tests;

public class VaultCryptoProviderTests
{
    private readonly VaultCryptoProvider _crypto = new();

    [Fact]
    public void Encrypt_then_Decrypt_with_same_key_returns_original_plaintext()
    {
        var salt = _crypto.GenerateSalt();
        var key = _crypto.DeriveKey("1234", salt, 1000);

        var ciphertext = _crypto.Encrypt(key, "hello vault");
        var plaintext = _crypto.Decrypt(key, ciphertext);

        Assert.Equal("hello vault", plaintext);
    }

    [Fact]
    public void Decrypt_with_wrong_key_throws_CryptographicException()
    {
        var salt = _crypto.GenerateSalt();
        var correctKey = _crypto.DeriveKey("1234", salt, 1000);
        var wrongKey = _crypto.DeriveKey("9999", salt, 1000);

        var ciphertext = _crypto.Encrypt(correctKey, "hello vault");

        Assert.ThrowsAny<CryptographicException>(() => _crypto.Decrypt(wrongKey, ciphertext));
    }

    [Fact]
    public void DeriveKey_is_deterministic_for_the_same_pin_salt_and_iterations()
    {
        var salt = _crypto.GenerateSalt();

        var key1 = _crypto.DeriveKey("4321", salt, 1000);
        var key2 = _crypto.DeriveKey("4321", salt, 1000);

        Assert.Equal(key1, key2);
    }

    [Fact]
    public void DeriveKey_produces_different_keys_for_different_pins()
    {
        var salt = _crypto.GenerateSalt();

        var key1 = _crypto.DeriveKey("1111", salt, 1000);
        var key2 = _crypto.DeriveKey("2222", salt, 1000);

        Assert.NotEqual(key1, key2);
    }

    [Fact]
    public void GenerateSalt_produces_different_salts_each_call()
    {
        var salt1 = _crypto.GenerateSalt();
        var salt2 = _crypto.GenerateSalt();

        Assert.NotEqual(salt1, salt2);
    }
}
