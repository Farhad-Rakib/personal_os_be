using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class BankAccountRepository : BaseRepository<BankAccount>, IBankAccountRepository, IVaultRotatable
{
    private readonly IVaultCryptoProvider _cryptoProvider;

    public BankAccountRepository(ApplicationDbContext dbContext, IVaultCryptoProvider cryptoProvider)
        : base(dbContext)
    {
        _cryptoProvider = cryptoProvider;
    }

    public async Task<IReadOnlyList<BankAccount>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await DbContext.BankAccounts
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<BankAccount?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public async Task ReencryptAllAsync(long userId, byte[] oldKey, byte[] newKey, CancellationToken cancellationToken = default)
    {
        var accounts = await DbSet.Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        foreach (var account in accounts)
        {
            var plaintext = _cryptoProvider.Decrypt(oldKey, account.AccountNumberEncrypted);
            account.AccountNumberEncrypted = _cryptoProvider.Encrypt(newKey, plaintext);
            Update(account);
        }
    }
}
