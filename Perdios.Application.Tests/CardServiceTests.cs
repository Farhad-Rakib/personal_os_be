using Perdios.Application.Cards;
using Perdios.Application.Cards.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class CardServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(
        CardService Service,
        FakeCardRepository Repository,
        FakeVaultEncryptionService VaultEncryptionService,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeCardRepository();
        var vaultEncryptionService = new FakeVaultEncryptionService();
        var unitOfWork = new FakeUnitOfWork();

        var service = new CardService(repository, vaultEncryptionService, unitOfWork);

        return new Harness(service, repository, vaultEncryptionService, unitOfWork);
    }

    private static CreateCardRequestDto ValidCreateRequest(string cardType = "Credit", string cardNumber = "4111111111111111") =>
        new(CardNetwork.Visa, cardType, cardNumber, "1234", "123", 12, DateTime.UtcNow.Year + 2, "Jane Doe", null, cardType == CardType.Credit ? 5000m : null, cardType == CardType.Credit ? 15 : null, "Notes");

    [Fact]
    public async Task CreateAsync_stores_number_pin_and_cvv_encrypted_not_in_plaintext()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(cardNumber: "4111111111119999"));

        var stored = (await h.Repository.GetByIdForUserAsync(result.Id, UserId))!;
        Assert.NotEqual("4111111111119999", stored.CardNumberEncrypted);
        Assert.NotEqual("1234", stored.PinEncrypted);
        Assert.NotEqual("123", stored.CvvEncrypted);
        Assert.Equal("9999", result.CardNumberLast4);
    }

    [Fact]
    public async Task CreateAsync_throws_VaultLockedException_when_the_vault_is_locked()
    {
        var h = CreateHarness();
        h.VaultEncryptionService.IsUnlocked = false;

        await Assert.ThrowsAsync<VaultLockedException>(() => h.Service.CreateAsync(UserId, ValidCreateRequest()));
    }

    [Fact]
    public async Task CardDto_never_exposes_the_encrypted_fields()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        var dtoProperties = typeof(CardDto).GetProperties().Select(p => p.Name);
        Assert.DoesNotContain(dtoProperties, name => name.Contains("Encrypted"));
        Assert.NotNull(result.CardNumberLast4);
    }

    [Fact]
    public async Task CreateAsync_discards_credit_only_fields_for_a_debit_card()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(cardType: CardType.Debit));

        Assert.Null(result.CreditLimit);
        Assert.Null(result.BillingCycleDay);
    }

    [Theory]
    [InlineData("number", "4111111111111111")]
    [InlineData("pin", "1234")]
    [InlineData("cvv", "123")]
    public async Task RevealAsync_returns_the_decrypted_value_for_the_requested_field(string field, string expected)
    {
        var h = CreateHarness();
        var card = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        var result = await h.Service.RevealAsync(UserId, card.Id, new RevealCardFieldRequestDto(field));

        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public async Task RevealAsync_records_the_reveal_against_the_correct_entity()
    {
        var h = CreateHarness();
        var card = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.RevealAsync(UserId, card.Id, new RevealCardFieldRequestDto("number"));

        var entry = Assert.Single(h.VaultEncryptionService.Decrypted);
        Assert.Equal(nameof(Card), entry.EntityType);
        Assert.Equal(card.Id, entry.EntityId);
    }

    [Fact]
    public async Task RevealAsync_throws_VaultLockedException_when_the_vault_is_locked()
    {
        var h = CreateHarness();
        var card = await h.Service.CreateAsync(UserId, ValidCreateRequest());
        h.VaultEncryptionService.IsUnlocked = false;

        await Assert.ThrowsAsync<VaultLockedException>(
            () => h.Service.RevealAsync(UserId, card.Id, new RevealCardFieldRequestDto("cvv")));
    }

    [Fact]
    public async Task GetByIdAsync_throws_NotFound_for_another_users_card()
    {
        var h = CreateHarness();
        var card = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<CardNotFoundException>(() => h.Service.GetByIdAsync(OtherUserId, card.Id));
    }

    [Fact]
    public async Task DeleteAsync_removes_the_card()
    {
        var h = CreateHarness();
        var card = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.DeleteAsync(UserId, card.Id);

        await Assert.ThrowsAsync<CardNotFoundException>(() => h.Service.GetByIdAsync(UserId, card.Id));
    }
}
