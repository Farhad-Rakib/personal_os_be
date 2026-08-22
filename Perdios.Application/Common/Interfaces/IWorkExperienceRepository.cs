using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IWorkExperienceRepository : IRepository<WorkExperience>
{
    Task<IReadOnlyList<WorkExperience>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
}
