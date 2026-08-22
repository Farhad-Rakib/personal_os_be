using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv;

public interface IWorkExperienceService
{
    Task<IReadOnlyList<WorkExperienceDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WorkExperienceDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<WorkExperienceDto> CreateAsync(CreateWorkExperienceRequestDto request, CancellationToken cancellationToken = default);
    Task<WorkExperienceDto> UpdateAsync(long id, UpdateWorkExperienceRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
