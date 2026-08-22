using Perdios.Application.BankAccounts;
using Perdios.Application.BankAccounts.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests;

public class BankAccountServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(
        BankAccountService Service,
        FakeBankAccountRepository Repository,
        FakeBankAccountBalanceHistoryRepository BalanceHistoryRepository,
        FakeVaultEncryptionService VaultEncryptionService,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeBankAccountRepository();
        var balanceHistoryRepository = new FakeBankAccountBalanceHistoryRepository();
        var vaultEncryptionService = new FakeVaultEncryptionService();
        var unitOfWork = new FakeUnitOfWork();

        var service = new BankAccountService(repository, balanceHistoryRepository, vaultEncryptionService, unitOfWork);

        return new Harness(service, repository, balanceHistoryRepository, vaultEncryptionService, unitOfWork);
    }

    private static CreateBankAccountRequestDto ValidCreateRequest(string accountNumber = "1234567890") =>
        new("Test Bank", "Primary Checking", accountNumber, Domain.Enums.BankAccountType.Savings, "Main Branch", "USD", 1000m, "Notes");

    [Fact]
    public async Task CreateAsync_stores_the_account_number_encrypted_not_in_plaintext()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest("9988776655"));

        var stored = (await h.Repository.GetByIdForUserAsync(result.Id, UserId))!;
        Assert.NotEqual("9988776655", stored.AccountNumberEncrypted);
        Assert.Equal("6655", result.AccountNumberLast4);
    }

    [Fact]
    public async Task CreateAsync_throws_VaultLockedException_when_the_vault_is_locked()
    {
        var h = CreateHarness();
        h.VaultEncryptionService.IsUnlocked = false;

        await Assert.ThrowsAsync<VaultLockedException>(() => h.Service.CreateAsync(UserId, ValidCreateRequest()));
    }

    [Fact]
    public async Task GetByIdAsync_throws_NotFound_for_another_users_account()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<BankAccountNotFoundException>(() => h.Service.GetByIdAsync(OtherUserId, account.Id));
    }

    [Fact]
    public async Task GetAllAsync_only_returns_the_requesting_users_accounts()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, ValidCreateRequest("1111111111"));
        await h.Service.CreateAsync(OtherUserId, ValidCreateRequest("2222222222"));

        var accounts = await h.Service.GetAllAsync(UserId);

        Assert.Single(accounts);
    }

    [Fact]
    public async Task UpdateBalanceAsync_appends_a_balance_history_entry_with_previous_and_new_values()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.UpdateBalanceAsync(UserId, account.Id, new UpdateBalanceRequestDto(1500m, "Salary deposit"));

        var history = await h.Service.GetBalanceHistoryAsync(UserId, account.Id);
        var entry = Assert.Single(history);
        Assert.Equal(1000m, entry.PreviousBalance);
        Assert.Equal(1500m, entry.NewBalance);
        Assert.Equal("Salary deposit", entry.Note);
    }

    [Fact]
    public async Task UpdateBalanceAsync_updates_the_accounts_current_balance()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        var updated = await h.Service.UpdateBalanceAsync(UserId, account.Id, new UpdateBalanceRequestDto(2500m, null));

        Assert.Equal(2500m, updated.CurrentBalance);
    }

    [Fact]
    public async Task RevealAccountNumberAsync_returns_the_decrypted_number()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest("5566778899"));

        var result = await h.Service.RevealAccountNumberAsync(UserId, account.Id);

        Assert.Equal("5566778899", result.AccountNumber);
    }

    [Fact]
    public async Task RevealAccountNumberAsync_records_the_reveal_against_the_correct_entity()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.RevealAccountNumberAsync(UserId, account.Id);

        var entry = Assert.Single(h.VaultEncryptionService.Decrypted);
        Assert.Equal(nameof(BankAccount), entry.EntityType);
        Assert.Equal(account.Id, entry.EntityId);
    }

    [Fact]
    public async Task RevealAccountNumberAsync_throws_VaultLockedException_when_the_vault_is_locked()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        h.VaultEncryptionService.IsUnlocked = false;

        await Assert.ThrowsAsync<VaultLockedException>(() => h.Service.RevealAccountNumberAsync(UserId, account.Id));
    }

    [Fact]
    public async Task DeleteAsync_removes_the_account()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.DeleteAsync(UserId, account.Id);

        await Assert.ThrowsAsync<BankAccountNotFoundException>(() => h.Service.GetByIdAsync(UserId, account.Id));
    }

    [Fact]
    public async Task UpdateAsync_does_not_change_the_encrypted_account_number()
    {
        var h = CreateHarness();
        var account = await h.Service.CreateAsync(UserId, ValidCreateRequest("1231231234"));

        await h.Service.UpdateAsync(UserId, account.Id, new UpdateBankAccountRequestDto("New Bank", "New Name", Domain.Enums.BankAccountType.Current, "New Branch", "EUR", "Updated"));

        var reveal = await h.Service.RevealAccountNumberAsync(UserId, account.Id);
        Assert.Equal("1231231234", reveal.AccountNumber);
    }
}
