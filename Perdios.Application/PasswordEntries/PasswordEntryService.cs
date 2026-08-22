using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.PasswordEntries.Dtos;
using Perdios.Application.Security;
using Perdios.Domain.Entities;

namespace Perdios.Application.PasswordEntries;

public sealed class PasswordEntryService : IPasswordEntryService
{
    private readonly IPasswordEntryRepository _passwordEntryRepository;
    private readonly IVaultEncryptionService _vaultEncryptionService;
    private readonly IUnitOfWork _unitOfWork;

    public PasswordEntryService(
        IPasswordEntryRepository passwordEntryRepository,
        IVaultEncryptionService vaultEncryptionService,
        IUnitOfWork unitOfWork)
    {
        _passwordEntryRepository = passwordEntryRepository;
        _vaultEncryptionService = vaultEncryptionService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<PasswordEntryDto>> GetAllAsync(long userId, string? search, string? category, CancellationToken cancellationToken = default)
    {
        var entries = await _passwordEntryRepository.SearchAsync(userId, search, category, cancellationToken);
        return entries.Select(ToDto).ToList();
    }

    public async Task<PasswordEntryDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var entry = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(entry);
    }

    public async Task<PasswordEntryDto> CreateAsync(long userId, CreatePasswordEntryRequestDto request, CancellationToken cancellationToken = default)
    {
        var entry = new PasswordEntry
        {
            UserId = userId,
            SiteName = request.SiteName,
            Url = request.Url,
            Username = request.Username,
            PasswordEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.Password, cancellationToken),
            Category = request.Category,
            Notes = request.Notes,
            LastChangedAt = DateTime.UtcNow
        };

        await _passwordEntryRepository.AddAsync(entry, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(entry);
    }

    public async Task<PasswordEntryDto> UpdateAsync(long userId, long id, UpdatePasswordEntryRequestDto request, CancellationToken cancellationToken = default)
    {
        var entry = await GetOwnedAsync(userId, id, cancellationToken);

        entry.SiteName = request.SiteName;
        entry.Url = request.Url;
        entry.Username = request.Username;
        entry.Category = request.Category;
        entry.Notes = request.Notes;

        if (!string.IsNullOrEmpty(request.Password))
        {
            entry.PasswordEncrypted = await _vaultEncryptionService.EncryptAsync(userId, request.Password, cancellationToken);
            entry.LastChangedAt = DateTime.UtcNow;
        }

        _passwordEntryRepository.Update(entry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(entry);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var entry = await GetOwnedAsync(userId, id, cancellationToken);

        _passwordEntryRepository.Delete(entry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<RevealPasswordResponseDto> RevealAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var entry = await GetOwnedAsync(userId, id, cancellationToken);

        var plaintext = await _vaultEncryptionService.DecryptAsync(
            userId, entry.PasswordEncrypted, nameof(PasswordEntry), entry.Id, cancellationToken);

        return new RevealPasswordResponseDto(plaintext);
    }

    private async Task<PasswordEntry> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _passwordEntryRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new PasswordEntryNotFoundException();
    }

    private static PasswordEntryDto ToDto(PasswordEntry entry) => new(
        entry.Id,
        entry.SiteName,
        entry.Url,
        entry.Username,
        entry.Category,
        entry.Notes,
        entry.LastChangedAt);
}
