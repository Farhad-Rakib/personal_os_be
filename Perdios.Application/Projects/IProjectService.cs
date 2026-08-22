using Perdios.Application.Projects.Dtos;

namespace Perdios.Application.Projects;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<ProjectDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<ProjectDto> CreateAsync(long userId, CreateProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<ProjectDto> UpdateAsync(long userId, long id, UpdateProjectRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}
