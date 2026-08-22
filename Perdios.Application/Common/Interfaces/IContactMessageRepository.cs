using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IContactMessageRepository : IRepository<ContactMessage>
{
    Task<IReadOnlyList<ContactMessage>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
}
