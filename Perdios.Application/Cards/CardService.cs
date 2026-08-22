using Perdios.Application.Cards.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Domain.Entities;

namespace Perdios.Application.Cards;

public sealed class CardService : ICardService
{
    private readonly ICardRepository _cardRepository;
    private readonly IVaultEncryptionService _vaultEncryptionService;
    private readonly IUnitOfWork _unitOfWork;

    public CardService(
        ICardRepository cardRepository,
        IVaultEncryptionService vaultEncryptionService,
        IUnitOfWork unitOfWork)
    {
        _cardRepository = cardRepository;
        _vaultEncryptionService = vaultEncryptionService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CardDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var cards = await _cardRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return cards.Select(ToDto).ToList();
    }

    public async Task<CardDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var card = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(card);
    }

    public async Task<CardDto> CreateAsync(long userId, CreateCardRequestDto request, CancellationToken cancellationToken = default)
    {
        var isCredit = request.CardType == Domain.Enums.CardType.Credit;

        var card = new Card
        {
            UserId = userId,
            BankAccountId = request.BankAccountId,
            CardNetwork = request.CardNetwork,
            CardType = request.CardType,
            CardNumberEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.CardNumber, cancellationToken),
            CardNumberLast4 = Last4(request.CardNumber),
            PinEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.Pin, cancellationToken),
            CvvEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.Cvv, cancellationToken),
            ExpiryMonth = request.ExpiryMonth,
            ExpiryYear = request.ExpiryYear,
            CardholderName = request.CardholderName,
            CreditLimit = isCredit ? request.CreditLimit : null,
            BillingCycleDay = isCredit ? request.BillingCycleDay : null,
            Notes = request.Notes
        };

        await _cardRepository.AddAsync(card, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(card);
    }

    public async Task<CardDto> UpdateAsync(long userId, long id, UpdateCardRequestDto request, CancellationToken cancellationToken = default)
    {
        var card = await GetOwnedAsync(userId, id, cancellationToken);
        var isCredit = request.CardType == Domain.Enums.CardType.Credit;

        card.BankAccountId = request.BankAccountId;
        card.CardNetwork = request.CardNetwork;
        card.CardType = request.CardType;
        card.CardNumberEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.CardNumber, cancellationToken);
        card.CardNumberLast4 = Last4(request.CardNumber);
        card.PinEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.Pin, cancellationToken);
        card.CvvEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.Cvv, cancellationToken);
        card.ExpiryMonth = request.ExpiryMonth;
        card.ExpiryYear = request.ExpiryYear;
        card.CardholderName = request.CardholderName;
        card.CreditLimit = isCredit ? request.CreditLimit : null;
        card.BillingCycleDay = isCredit ? request.BillingCycleDay : null;
        card.Notes = request.Notes;

        _cardRepository.Update(card);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(card);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var card = await GetOwnedAsync(userId, id, cancellationToken);

        _cardRepository.Delete(card);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<RevealCardFieldResponseDto> RevealAsync(long userId, long id, RevealCardFieldRequestDto request, CancellationToken cancellationToken = default)
    {
        var card = await GetOwnedAsync(userId, id, cancellationToken);

        var ciphertext = request.Field switch
        {
            "number" => card.CardNumberEncrypted,
            "pin" => card.PinEncrypted,
            "cvv" => card.CvvEncrypted,
            _ => throw new ArgumentOutOfRangeException(nameof(request), "Unsupported reveal field.")
        };

        var plaintext = await _vaultEncryptionService.DecryptAsync(userId, ciphertext, nameof(Card), card.Id, cancellationToken);
        return new RevealCardFieldResponseDto(plaintext);
    }

    private async Task<Card> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _cardRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new CardNotFoundException();
    }

    private static string Last4(string cardNumber)
    {
        var digitsOnly = new string(cardNumber.Where(char.IsDigit).ToArray());
        return digitsOnly.Length <= 4 ? digitsOnly : digitsOnly[^4..];
    }

    private static CardDto ToDto(Card card) => new(
        card.Id,
        card.CardNetwork,
        card.CardType,
        card.CardNumberLast4,
        card.ExpiryMonth,
        card.ExpiryYear,
        card.CardholderName,
        card.BankAccountId,
        card.CreditLimit,
        card.BillingCycleDay,
        card.Notes);
}
