using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IPasswordEntryRepository : IRepository<PasswordEntry>
{
    Task<IReadOnlyList<PasswordEntry>> SearchAsync(long userId, string? search, string? category, CancellationToken cancellationToken = default);
    Task<PasswordEntry?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
