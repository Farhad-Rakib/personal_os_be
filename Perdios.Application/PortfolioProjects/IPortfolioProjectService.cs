using Perdios.Application.PortfolioProjects.Dtos;

namespace Perdios.Application.PortfolioProjects;

public interface IPortfolioProjectService
{
    Task<IReadOnlyList<PortfolioProjectDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PortfolioProjectDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<PortfolioProjectDto> CreateAsync(CreatePortfolioProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<PortfolioProjectDto> UpdateAsync(long id, UpdatePortfolioProjectRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
