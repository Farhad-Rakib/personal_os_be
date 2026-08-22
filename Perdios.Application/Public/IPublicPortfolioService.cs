using Perdios.Application.Public.Dtos;

namespace Perdios.Application.Public;

public interface IPublicPortfolioService
{
    Task<IReadOnlyList<PublicPortfolioProjectDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
