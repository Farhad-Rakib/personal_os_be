using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface ISkillCategoryRepository : IRepository<SkillCategory>
{
    Task<IReadOnlyList<SkillCategory>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
}
