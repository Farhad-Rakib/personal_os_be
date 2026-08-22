using Perdios.Application.Common.Exceptions;
using Perdios.Application.Security;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeVaultEncryptionService : IVaultEncryptionService
{
    private const string Prefix = "enc:";

    public bool IsUnlocked { get; set; } = true;
    public List<(string EntityType, long EntityId)> Decrypted { get; } = new();

    public Task<string> EncryptAsync(long userId, string plaintext, CancellationToken cancellationToken = default)
    {
        if (!IsUnlocked)
            throw new VaultLockedException();

        return Task.FromResult(Prefix + plaintext);
    }

    public Task<string> DecryptAsync(long userId, string ciphertext, string entityType, long entityId, CancellationToken cancellationToken = default)
    {
        if (!IsUnlocked)
            throw new VaultLockedException();

        Decrypted.Add((entityType, entityId));
        var plaintext = ciphertext.StartsWith(Prefix) ? ciphertext[Prefix.Length..] : ciphertext;
        return Task.FromResult(plaintext);
    }
}
