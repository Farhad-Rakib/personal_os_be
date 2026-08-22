using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IPortfolioProjectRepository : IRepository<PortfolioProject>
{
    Task<IReadOnlyList<PortfolioProject>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
}
