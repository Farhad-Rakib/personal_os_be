using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IPropertyDocumentRepository : IRepository<PropertyDocument>
{
    Task<IReadOnlyList<PropertyDocument>> GetAllByUserIdAsync(long userId, string? category, CancellationToken cancellationToken = default);
    Task<PropertyDocument?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
