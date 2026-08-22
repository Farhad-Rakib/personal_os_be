using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv;

public interface ISkillCategoryService
{
    Task<IReadOnlyList<SkillCategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SkillCategoryDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<SkillCategoryDto> CreateAsync(CreateSkillCategoryRequestDto request, CancellationToken cancellationToken = default);
    Task<SkillCategoryDto> UpdateAsync(long id, UpdateSkillCategoryRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
