using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class PasswordEntryRepository : BaseRepository<PasswordEntry>, IPasswordEntryRepository, IVaultRotatable
{
    private readonly IVaultCryptoProvider _cryptoProvider;

    public PasswordEntryRepository(ApplicationDbContext dbContext, IVaultCryptoProvider cryptoProvider)
        : base(dbContext)
    {
        _cryptoProvider = cryptoProvider;
    }

    public async Task<IReadOnlyList<PasswordEntry>> SearchAsync(long userId, string? search, string? category, CancellationToken cancellationToken = default)
    {
        var query = DbContext.PasswordEntries.AsNoTracking().Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = $"%{search.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.SiteName, term) ||
                (x.Url != null && EF.Functions.ILike(x.Url, term)) ||
                EF.Functions.ILike(x.Username, term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category == category);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<PasswordEntry?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public async Task ReencryptAllAsync(long userId, byte[] oldKey, byte[] newKey, CancellationToken cancellationToken = default)
    {
        var entries = await DbSet.Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        foreach (var entry in entries)
        {
            var plaintext = _cryptoProvider.Decrypt(oldKey, entry.PasswordEncrypted);
            entry.PasswordEncrypted = _cryptoProvider.Encrypt(newKey, plaintext);
            Update(entry);
        }
    }
}
