using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class CardRepository : BaseRepository<Card>, ICardRepository, IVaultRotatable
{
    private readonly IVaultCryptoProvider _cryptoProvider;

    public CardRepository(ApplicationDbContext dbContext, IVaultCryptoProvider cryptoProvider)
        : base(dbContext)
    {
        _cryptoProvider = cryptoProvider;
    }

    public async Task<IReadOnlyList<Card>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Cards
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Card?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public async Task ReencryptAllAsync(long userId, byte[] oldKey, byte[] newKey, CancellationToken cancellationToken = default)
    {
        var cards = await DbSet.Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        foreach (var card in cards)
        {
            card.CardNumberEncrypted = ReencryptField(card.CardNumberEncrypted, oldKey, newKey);
            card.PinEncrypted = ReencryptField(card.PinEncrypted, oldKey, newKey);
            card.CvvEncrypted = ReencryptField(card.CvvEncrypted, oldKey, newKey);
            Update(card);
        }
    }

    private string ReencryptField(string ciphertext, byte[] oldKey, byte[] newKey)
    {
        var plaintext = _cryptoProvider.Decrypt(oldKey, ciphertext);
        return _cryptoProvider.Encrypt(newKey, plaintext);
    }
}
