using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IAboutPageContentRepository : IRepository<AboutPageContent>
{
    /// <summary>The single row, or null if the about page has never been set.</summary>
    Task<AboutPageContent?> GetAsync(CancellationToken cancellationToken = default);
}
