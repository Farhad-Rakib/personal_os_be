using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IEducationEntryRepository : IRepository<EducationEntry>
{
    Task<IReadOnlyList<EducationEntry>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
}
