using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Infrastructure.Security;

public sealed class VaultEncryptionService : IVaultEncryptionService
{
    private readonly IAppCache _cache;
    private readonly IVaultCryptoProvider _cryptoProvider;
    private readonly IVaultAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly VaultOptions _options;

    public VaultEncryptionService(
        IAppCache cache,
        IVaultCryptoProvider cryptoProvider,
        IVaultAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork,
        IOptions<VaultOptions> options)
    {
        _cache = cache;
        _cryptoProvider = cryptoProvider;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
        _options = options.Value;
    }

    public async Task<string> EncryptAsync(long userId, string plaintext, CancellationToken cancellationToken = default)
    {
        var key = await GetUnlockedKeyAsync(userId, cancellationToken);
        return _cryptoProvider.Encrypt(key, plaintext);
    }

    public async Task<string> DecryptAsync(long userId, string ciphertext, string entityType, long entityId, CancellationToken cancellationToken = default)
    {
        var key = await GetUnlockedKeyAsync(userId, cancellationToken);
        var plaintext = _cryptoProvider.Decrypt(key, ciphertext);

        await _auditLogRepository.AddAsync(
            new VaultAuditLog { UserId = userId, Action = VaultAuditAction.Reveal, EntityType = entityType, EntityId = entityId },
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return plaintext;
    }

    private async Task<byte[]> GetUnlockedKeyAsync(long userId, CancellationToken cancellationToken)
    {
        var cacheKey = VaultCacheKeys.UnlockedKey(userId);
        var entry = await _cache.GetAsync<VaultUnlockCacheEntry>(cacheKey, cancellationToken);
        if (entry is null)
            throw new VaultLockedException();

        // Refresh the TTL on every use so the auto-lock window is "idle
        // time since last vault operation," not a fixed timer from unlock.
        var ttl = TimeSpan.FromMinutes(_options.AutoLockMinutes);
        await _cache.SetAsync(cacheKey, entry with { ExpiresAtUtc = DateTime.UtcNow.Add(ttl) }, ttl, cancellationToken);

        return entry.Key;
    }
}
