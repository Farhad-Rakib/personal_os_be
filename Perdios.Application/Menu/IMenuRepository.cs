using Perdios.Domain.Entities;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace Perdios.Application.Menu
{
    public interface IMenuRepository
    {
        Task<List<Perdios.Domain.Entities.Menu>> GetRootMenusWithChildrenAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Perdios.Domain.Entities.Menu>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Perdios.Domain.Entities.Menu?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Perdios.Domain.Entities.Menu> CreateAsync(Perdios.Domain.Entities.Menu menu, CancellationToken cancellationToken = default);
        Task UpdateAsync(Perdios.Domain.Entities.Menu menu, CancellationToken cancellationToken = default);
        Task DeleteAsync(Perdios.Domain.Entities.Menu menu, CancellationToken cancellationToken = default);
    }
}
