using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Security;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;
using Perdios.Infrastructure.Security;

namespace Perdios.Application.Tests;

public class VaultEncryptionServiceTests
{
    private const long UserId = 1;

    private static VaultEncryptionService CreateService(
        FakeAppCache cache,
        FakeVaultAuditLogRepository auditLogRepository,
        FakeUnitOfWork unitOfWork,
        VaultCryptoProvider? crypto = null)
    {
        return new VaultEncryptionService(
            cache,
            crypto ?? new VaultCryptoProvider(),
            auditLogRepository,
            unitOfWork,
            Options.Create(new VaultOptions { AutoLockMinutes = 10 }));
    }

    [Fact]
    public async Task DecryptAsync_throws_VaultLockedException_when_vault_is_not_unlocked()
    {
        var service = CreateService(new FakeAppCache(), new FakeVaultAuditLogRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<VaultLockedException>(
            () => service.DecryptAsync(UserId, "anything", "Card", 1));
    }

    [Fact]
    public async Task EncryptAsync_throws_VaultLockedException_when_vault_is_not_unlocked()
    {
        var service = CreateService(new FakeAppCache(), new FakeVaultAuditLogRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<VaultLockedException>(
            () => service.EncryptAsync(UserId, "some secret"));
    }

    [Fact]
    public async Task Encrypt_then_Decrypt_roundtrips_once_vault_is_unlocked()
    {
        var crypto = new VaultCryptoProvider();
        var key = crypto.DeriveKey("1234", crypto.GenerateSalt(), 1000);
        var cache = new FakeAppCache();
        await cache.SetAsync(VaultCacheKeys.UnlockedKey(UserId), new VaultUnlockCacheEntry(key, DateTime.UtcNow.AddMinutes(10)), TimeSpan.FromMinutes(10));

        var service = CreateService(cache, new FakeVaultAuditLogRepository(), new FakeUnitOfWork(), crypto);

        var ciphertext = await service.EncryptAsync(UserId, "4111 1111 1111 1111");
        var plaintext = await service.DecryptAsync(UserId, ciphertext, "Card", 42);

        Assert.Equal("4111 1111 1111 1111", plaintext);
    }

    [Fact]
    public async Task DecryptAsync_records_a_Reveal_audit_log_entry_for_the_correct_entity()
    {
        var crypto = new VaultCryptoProvider();
        var key = crypto.DeriveKey("1234", crypto.GenerateSalt(), 1000);
        var cache = new FakeAppCache();
        await cache.SetAsync(VaultCacheKeys.UnlockedKey(UserId), new VaultUnlockCacheEntry(key, DateTime.UtcNow.AddMinutes(10)), TimeSpan.FromMinutes(10));
        var auditLogRepository = new FakeVaultAuditLogRepository();
        var unitOfWork = new FakeUnitOfWork();

        var service = CreateService(cache, auditLogRepository, unitOfWork, crypto);
        var ciphertext = crypto.Encrypt(key, "hunter2");

        await service.DecryptAsync(UserId, ciphertext, "PasswordEntry", 7);

        var entry = Assert.Single(auditLogRepository.Added);
        Assert.Equal(VaultAuditAction.Reveal, entry.Action);
        Assert.Equal("PasswordEntry", entry.EntityType);
        Assert.Equal(7, entry.EntityId);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task EncryptAsync_does_not_write_an_audit_log_entry()
    {
        var crypto = new VaultCryptoProvider();
        var key = crypto.DeriveKey("1234", crypto.GenerateSalt(), 1000);
        var cache = new FakeAppCache();
        await cache.SetAsync(VaultCacheKeys.UnlockedKey(UserId), new VaultUnlockCacheEntry(key, DateTime.UtcNow.AddMinutes(10)), TimeSpan.FromMinutes(10));
        var auditLogRepository = new FakeVaultAuditLogRepository();

        var service = CreateService(cache, auditLogRepository, new FakeUnitOfWork(), crypto);

        await service.EncryptAsync(UserId, "new secret");

        Assert.Empty(auditLogRepository.Added);
    }
}
