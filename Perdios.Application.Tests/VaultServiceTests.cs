using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Application.Vault;
using Perdios.Application.Vault.Dtos;
using Perdios.Domain.Enums;
using Perdios.Infrastructure.Security;

namespace Perdios.Application.Tests;

public class VaultServiceTests
{
    private const long UserId = 1;

    private sealed record Harness(
        VaultService Service,
        FakeVaultSettingsRepository SettingsRepository,
        FakeVaultAuditLogRepository AuditLogRepository,
        FakeAppCache Cache,
        FakeUnitOfWork UnitOfWork,
        List<FakeVaultRotatable> Rotatables);

    private static Harness CreateHarness(int rotatableCount = 0)
    {
        var settingsRepository = new FakeVaultSettingsRepository();
        var auditLogRepository = new FakeVaultAuditLogRepository();
        var cache = new FakeAppCache();
        var unitOfWork = new FakeUnitOfWork();
        var rotatables = Enumerable.Range(0, rotatableCount).Select(_ => new FakeVaultRotatable()).ToList();

        var service = new VaultService(
            settingsRepository,
            auditLogRepository,
            new VaultCryptoProvider(),
            cache,
            unitOfWork,
            rotatables,
            Options.Create(new VaultOptions { AutoLockMinutes = 10, DefaultPbkdf2Iterations = 1000 }));

        return new Harness(service, settingsRepository, auditLogRepository, cache, unitOfWork, rotatables);
    }

    [Fact]
    public async Task GetStatusAsync_reports_not_set_up_and_not_unlocked_initially()
    {
        var h = CreateHarness();

        var status = await h.Service.GetStatusAsync(UserId);

        Assert.False(status.IsSetUp);
        Assert.False(status.IsUnlocked);
    }

    [Fact]
    public async Task SetupAsync_creates_settings_and_unlocks_the_vault()
    {
        var h = CreateHarness();

        var result = await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        Assert.True(result.IsUnlocked);
        var status = await h.Service.GetStatusAsync(UserId);
        Assert.True(status.IsSetUp);
        Assert.True(status.IsUnlocked);
    }

    [Fact]
    public async Task SetupAsync_writes_a_Setup_audit_log_entry()
    {
        var h = CreateHarness();

        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        var entry = Assert.Single(h.AuditLogRepository.Added);
        Assert.Equal(VaultAuditAction.Setup, entry.Action);
    }

    [Fact]
    public async Task SetupAsync_throws_when_already_set_up()
    {
        var h = CreateHarness();
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        await Assert.ThrowsAsync<VaultAlreadySetUpException>(
            () => h.Service.SetupAsync(UserId, new VaultSetupRequestDto("5678", "5678")));
    }

    [Fact]
    public async Task UnlockAsync_throws_when_vault_has_not_been_set_up()
    {
        var h = CreateHarness();

        await Assert.ThrowsAsync<VaultNotSetUpException>(
            () => h.Service.UnlockAsync(UserId, new VaultUnlockRequestDto("1234")));
    }

    [Fact]
    public async Task UnlockAsync_with_the_correct_pin_unlocks_the_vault()
    {
        var h = CreateHarness();
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));
        await h.Service.LockAsync(UserId);

        var result = await h.Service.UnlockAsync(UserId, new VaultUnlockRequestDto("1234"));

        Assert.True(result.IsUnlocked);
    }

    [Fact]
    public async Task UnlockAsync_with_the_wrong_pin_throws_and_does_not_unlock()
    {
        var h = CreateHarness();
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));
        await h.Service.LockAsync(UserId);

        await Assert.ThrowsAsync<InvalidVaultPinException>(
            () => h.Service.UnlockAsync(UserId, new VaultUnlockRequestDto("0000")));

        var status = await h.Service.GetStatusAsync(UserId);
        Assert.False(status.IsUnlocked);
    }

    [Fact]
    public async Task LockAsync_locks_a_previously_unlocked_vault()
    {
        var h = CreateHarness();
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        await h.Service.LockAsync(UserId);

        var status = await h.Service.GetStatusAsync(UserId);
        Assert.False(status.IsUnlocked);
    }

    [Fact]
    public async Task ChangePinAsync_with_wrong_current_pin_throws_and_does_not_call_rotatables()
    {
        var h = CreateHarness(rotatableCount: 1);
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        await Assert.ThrowsAsync<InvalidVaultPinException>(
            () => h.Service.ChangePinAsync(UserId, new VaultChangePinRequestDto("0000", "5678", "5678")));

        Assert.Equal(0, h.Rotatables[0].CallCount);
        Assert.True(h.UnitOfWork.TransactionRolledBack || !h.UnitOfWork.TransactionBegun);
    }

    [Fact]
    public async Task ChangePinAsync_with_correct_current_pin_rotates_every_registered_rotatable()
    {
        var h = CreateHarness(rotatableCount: 2);
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        await h.Service.ChangePinAsync(UserId, new VaultChangePinRequestDto("1234", "5678", "5678"));

        Assert.All(h.Rotatables, r => Assert.Equal(1, r.CallCount));
        Assert.True(h.UnitOfWork.TransactionCommitted);
    }

    [Fact]
    public async Task ChangePinAsync_makes_the_old_pin_stop_working_and_the_new_pin_work()
    {
        var h = CreateHarness();
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        await h.Service.ChangePinAsync(UserId, new VaultChangePinRequestDto("1234", "5678", "5678"));
        await h.Service.LockAsync(UserId);

        await Assert.ThrowsAsync<InvalidVaultPinException>(
            () => h.Service.UnlockAsync(UserId, new VaultUnlockRequestDto("1234")));

        var result = await h.Service.UnlockAsync(UserId, new VaultUnlockRequestDto("5678"));
        Assert.True(result.IsUnlocked);
    }

    [Fact]
    public async Task ChangePinAsync_passes_the_correct_old_and_new_keys_to_rotatables()
    {
        var h = CreateHarness(rotatableCount: 1);
        await h.Service.SetupAsync(UserId, new VaultSetupRequestDto("1234", "1234"));

        await h.Service.ChangePinAsync(UserId, new VaultChangePinRequestDto("1234", "5678", "5678"));

        var rotatable = h.Rotatables[0];
        Assert.NotNull(rotatable.LastOldKey);
        Assert.NotNull(rotatable.LastNewKey);
        Assert.NotEqual(rotatable.LastOldKey, rotatable.LastNewKey);
    }
}
