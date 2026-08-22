using Perdios.Application.PasswordEntries.Dtos;

namespace Perdios.Application.PasswordEntries;

public interface IPasswordEntryService
{
    Task<IReadOnlyList<PasswordEntryDto>> GetAllAsync(long userId, string? search, string? category, CancellationToken cancellationToken = default);
    Task<PasswordEntryDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<PasswordEntryDto> CreateAsync(long userId, CreatePasswordEntryRequestDto request, CancellationToken cancellationToken = default);
    Task<PasswordEntryDto> UpdateAsync(long userId, long id, UpdatePasswordEntryRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<RevealPasswordResponseDto> RevealAsync(long userId, long id, CancellationToken cancellationToken = default);
}
