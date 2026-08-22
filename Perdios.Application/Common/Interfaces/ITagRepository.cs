using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface ITagRepository : IRepository<Tag>
{
    /// <summary>Resolves each name to an existing Tag or a newly-Added (not yet saved) one, case-insensitively de-duplicated.</summary>
    Task<IReadOnlyList<Tag>> GetOrCreateManyAsync(IEnumerable<string> names, CancellationToken cancellationToken = default);
}
