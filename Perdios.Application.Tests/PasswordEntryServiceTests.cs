using Perdios.Application.Common.Exceptions;
using Perdios.Application.PasswordEntries;
using Perdios.Application.PasswordEntries.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests;

public class PasswordEntryServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(
        PasswordEntryService Service,
        FakePasswordEntryRepository Repository,
        FakeVaultEncryptionService VaultEncryptionService,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakePasswordEntryRepository();
        var vaultEncryptionService = new FakeVaultEncryptionService();
        var unitOfWork = new FakeUnitOfWork();

        var service = new PasswordEntryService(repository, vaultEncryptionService, unitOfWork);

        return new Harness(service, repository, vaultEncryptionService, unitOfWork);
    }

    private static CreatePasswordEntryRequestDto ValidCreateRequest(string password = "hunter2", string? category = "Email") =>
        new("Example Site", "https://example.com", "jane@example.com", password, category, "Notes");

    [Fact]
    public async Task CreateAsync_stores_the_password_encrypted_not_in_plaintext()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest("correct horse battery staple"));

        var stored = (await h.Repository.GetByIdForUserAsync(result.Id, UserId))!;
        Assert.NotEqual("correct horse battery staple", stored.PasswordEncrypted);
    }

    [Fact]
    public async Task CreateAsync_throws_VaultLockedException_when_the_vault_is_locked()
    {
        var h = CreateHarness();
        h.VaultEncryptionService.IsUnlocked = false;

        await Assert.ThrowsAsync<VaultLockedException>(() => h.Service.CreateAsync(UserId, ValidCreateRequest()));
    }

    [Fact]
    public async Task CreateAsync_sets_LastChangedAt()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        Assert.NotNull(result.LastChangedAt);
    }

    [Fact]
    public async Task PasswordEntryDto_never_exposes_the_password_or_encrypted_field()
    {
        var dtoProperties = typeof(PasswordEntryDto).GetProperties().Select(p => p.Name);
        Assert.DoesNotContain(dtoProperties, name => name.Contains("Password", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetByIdAsync_throws_NotFound_for_another_users_entry()
    {
        var h = CreateHarness();
        var entry = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<PasswordEntryNotFoundException>(() => h.Service.GetByIdAsync(OtherUserId, entry.Id));
    }

    [Fact]
    public async Task GetAllAsync_only_returns_the_requesting_users_entries()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, ValidCreateRequest());
        await h.Service.CreateAsync(OtherUserId, ValidCreateRequest());

        var entries = await h.Service.GetAllAsync(UserId, null, null);

        Assert.Single(entries);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_search_term()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, new CreatePasswordEntryRequestDto("GitHub", "https://github.com", "jane", "pw1", "Dev", null));
        await h.Service.CreateAsync(UserId, new CreatePasswordEntryRequestDto("Netflix", "https://netflix.com", "jane", "pw2", "Media", null));

        var entries = await h.Service.GetAllAsync(UserId, "github", null);

        var entry = Assert.Single(entries);
        Assert.Equal("GitHub", entry.SiteName);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_category()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, new CreatePasswordEntryRequestDto("GitHub", null, "jane", "pw1", "Dev", null));
        await h.Service.CreateAsync(UserId, new CreatePasswordEntryRequestDto("Netflix", null, "jane", "pw2", "Media", null));

        var entries = await h.Service.GetAllAsync(UserId, null, "Media");

        var entry = Assert.Single(entries);
        Assert.Equal("Netflix", entry.SiteName);
    }

    [Fact]
    public async Task RevealAsync_returns_the_decrypted_password()
    {
        var h = CreateHarness();
        var entry = await h.Service.CreateAsync(UserId, ValidCreateRequest("s3cr3t!"));

        var result = await h.Service.RevealAsync(UserId, entry.Id);

        Assert.Equal("s3cr3t!", result.Password);
    }

    [Fact]
    public async Task RevealAsync_records_the_reveal_against_the_correct_entity()
    {
        var h = CreateHarness();
        var entry = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.RevealAsync(UserId, entry.Id);

        var recorded = Assert.Single(h.VaultEncryptionService.Decrypted);
        Assert.Equal(nameof(PasswordEntry), recorded.EntityType);
        Assert.Equal(entry.Id, recorded.EntityId);
    }

    [Fact]
    public async Task RevealAsync_throws_VaultLockedException_when_the_vault_is_locked()
    {
        var h = CreateHarness();
        var entry = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        h.VaultEncryptionService.IsUnlocked = false;

        await Assert.ThrowsAsync<VaultLockedException>(() => h.Service.RevealAsync(UserId, entry.Id));
    }

    [Fact]
    public async Task UpdateAsync_without_a_new_password_leaves_the_stored_password_unchanged()
    {
        var h = CreateHarness();
        var entry = await h.Service.CreateAsync(UserId, ValidCreateRequest("original-password"));

        await h.Service.UpdateAsync(UserId, entry.Id, new UpdatePasswordEntryRequestDto("New Name", null, "jane", null, "Dev", null));

        var revealed = await h.Service.RevealAsync(UserId, entry.Id);
        Assert.Equal("original-password", revealed.Password);
    }

    [Fact]
    public async Task UpdateAsync_with_a_new_password_reencrypts_it_and_refreshes_LastChangedAt()
    {
        var h = CreateHarness();
        var entry = await h.Service.CreateAsync(UserId, ValidCreateRequest("original-password"));
        var originalLastChanged = entry.LastChangedAt;

        var updated = await h.Service.UpdateAsync(UserId, entry.Id, new UpdatePasswordEntryRequestDto("New Name", null, "jane", "new-password", "Dev", null));

        var revealed = await h.Service.RevealAsync(UserId, entry.Id);
        Assert.Equal("new-password", revealed.Password);
        Assert.True(updated.LastChangedAt >= originalLastChanged);
    }

    [Fact]
    public async Task DeleteAsync_removes_the_entry()
    {
        var h = CreateHarness();
        var entry = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.DeleteAsync(UserId, entry.Id);

        await Assert.ThrowsAsync<PasswordEntryNotFoundException>(() => h.Service.GetByIdAsync(UserId, entry.Id));
    }
}
