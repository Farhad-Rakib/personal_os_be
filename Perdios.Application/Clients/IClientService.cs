using Perdios.Application.Clients.Dtos;

namespace Perdios.Application.Clients;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<ClientDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<ClientDto> CreateAsync(long userId, CreateClientRequestDto request, CancellationToken cancellationToken = default);
    Task<ClientDto> UpdateAsync(long userId, long id, UpdateClientRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}
