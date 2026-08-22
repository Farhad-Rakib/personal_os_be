using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface ICvProfileRepository : IRepository<CvProfile>
{
    /// <summary>The single row, or null if the CV profile has never been set.</summary>
    Task<CvProfile?> GetAsync(CancellationToken cancellationToken = default);
}
