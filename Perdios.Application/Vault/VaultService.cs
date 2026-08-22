using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Application.Vault.Dtos;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Vault;

public sealed class VaultService : IVaultService
{
    private readonly IVaultSettingsRepository _vaultSettingsRepository;
    private readonly IVaultAuditLogRepository _vaultAuditLogRepository;
    private readonly IVaultCryptoProvider _cryptoProvider;
    private readonly IAppCache _cache;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IVaultRotatable> _rotatables;
    private readonly VaultOptions _options;

    public VaultService(
        IVaultSettingsRepository vaultSettingsRepository,
        IVaultAuditLogRepository vaultAuditLogRepository,
        IVaultCryptoProvider cryptoProvider,
        IAppCache cache,
        IUnitOfWork unitOfWork,
        IEnumerable<IVaultRotatable> rotatables,
        IOptions<VaultOptions> options)
    {
        _vaultSettingsRepository = vaultSettingsRepository;
        _vaultAuditLogRepository = vaultAuditLogRepository;
        _cryptoProvider = cryptoProvider;
        _cache = cache;
        _unitOfWork = unitOfWork;
        _rotatables = rotatables;
        _options = options.Value;
    }

    public async Task<VaultStatusDto> GetStatusAsync(long userId, CancellationToken cancellationToken = default)
    {
        var settings = await _vaultSettingsRepository.GetByUserIdAsync(userId, cancellationToken);
        var entry = await _cache.GetAsync<VaultUnlockCacheEntry>(VaultCacheKeys.UnlockedKey(userId), cancellationToken);

        return new VaultStatusDto(
            IsSetUp: settings is not null,
            IsUnlocked: entry is not null,
            ExpiresAt: entry?.ExpiresAtUtc);
    }

    public async Task<VaultUnlockResultDto> SetupAsync(long userId, VaultSetupRequestDto request, CancellationToken cancellationToken = default)
    {
        var existing = await _vaultSettingsRepository.GetByUserIdAsync(userId, cancellationToken);
        if (existing is not null)
            throw new VaultAlreadySetUpException();

        var salt = _cryptoProvider.GenerateSalt();
        var key = _cryptoProvider.DeriveKey(request.Pin, salt, _options.DefaultPbkdf2Iterations);
        var canary = _cryptoProvider.Encrypt(key, VaultConstants.CanaryPlaintext);

        var settings = new VaultSettings
        {
            UserId = userId,
            Salt = Convert.ToBase64String(salt),
            Iterations = _options.DefaultPbkdf2Iterations,
            CanaryCiphertext = canary
        };

        await _vaultSettingsRepository.AddAsync(settings, cancellationToken);
        await LogAsync(userId, VaultAuditAction.Setup, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await StoreUnlockedKeyAsync(userId, key, cancellationToken);
    }

    public async Task<VaultUnlockResultDto> UnlockAsync(long userId, VaultUnlockRequestDto request, CancellationToken cancellationToken = default)
    {
        var settings = await _vaultSettingsRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new VaultNotSetUpException();

        var key = DeriveAndVerify(settings, request.Pin);

        await LogAsync(userId, VaultAuditAction.Unlock, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await StoreUnlockedKeyAsync(userId, key, cancellationToken);
    }

    public async Task LockAsync(long userId, CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync(VaultCacheKeys.UnlockedKey(userId), cancellationToken);

        await LogAsync(userId, VaultAuditAction.Lock, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<VaultUnlockResultDto> ChangePinAsync(long userId, VaultChangePinRequestDto request, CancellationToken cancellationToken = default)
    {
        var settings = await _vaultSettingsRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new VaultNotSetUpException();

        var oldKey = DeriveAndVerify(settings, request.CurrentPin);

        var newSalt = _cryptoProvider.GenerateSalt();
        var newKey = _cryptoProvider.DeriveKey(request.NewPin, newSalt, _options.DefaultPbkdf2Iterations);
        var newCanary = _cryptoProvider.Encrypt(newKey, VaultConstants.CanaryPlaintext);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var rotatable in _rotatables)
            {
                await rotatable.ReencryptAllAsync(userId, oldKey, newKey, cancellationToken);
            }

            settings.Salt = Convert.ToBase64String(newSalt);
            settings.Iterations = _options.DefaultPbkdf2Iterations;
            settings.CanaryCiphertext = newCanary;
            _vaultSettingsRepository.Update(settings);

            await LogAsync(userId, VaultAuditAction.ChangePin, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        return await StoreUnlockedKeyAsync(userId, newKey, cancellationToken);
    }

    private byte[] DeriveAndVerify(VaultSettings settings, string pin)
    {
        var salt = Convert.FromBase64String(settings.Salt);
        var key = _cryptoProvider.DeriveKey(pin, salt, settings.Iterations);

        try
        {
            _cryptoProvider.Decrypt(key, settings.CanaryCiphertext);
        }
        catch (CryptographicException)
        {
            throw new InvalidVaultPinException();
        }
        catch (FormatException)
        {
            throw new InvalidVaultPinException();
        }

        return key;
    }

    private async Task<VaultUnlockResultDto> StoreUnlockedKeyAsync(long userId, byte[] key, CancellationToken cancellationToken)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_options.AutoLockMinutes);
        await _cache.SetAsync(
            VaultCacheKeys.UnlockedKey(userId),
            new VaultUnlockCacheEntry(key, expiresAt),
            TimeSpan.FromMinutes(_options.AutoLockMinutes),
            cancellationToken);

        return new VaultUnlockResultDto(true, expiresAt);
    }

    private async Task LogAsync(long userId, string action, CancellationToken cancellationToken)
    {
        await _vaultAuditLogRepository.AddAsync(
            new VaultAuditLog { UserId = userId, Action = action },
            cancellationToken);
    }
}
