using Perdios.Application.Clients.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Clients;

public sealed class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ClientService(IClientRepository clientRepository, IUnitOfWork unitOfWork)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ClientDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var clients = await _clientRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return clients.Select(ToDto).ToList();
    }

    public async Task<ClientDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var client = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(client);
    }

    public async Task<ClientDto> CreateAsync(long userId, CreateClientRequestDto request, CancellationToken cancellationToken = default)
    {
        var client = new Client
        {
            UserId = userId,
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Notes = request.Notes
        };

        await _clientRepository.AddAsync(client, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(client);
    }

    public async Task<ClientDto> UpdateAsync(long userId, long id, UpdateClientRequestDto request, CancellationToken cancellationToken = default)
    {
        var client = await GetOwnedAsync(userId, id, cancellationToken);

        client.Name = request.Name;
        client.Email = request.Email;
        client.Phone = request.Phone;
        client.Notes = request.Notes;

        _clientRepository.Update(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(client);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var client = await GetOwnedAsync(userId, id, cancellationToken);

        if (await _clientRepository.IsInUseAsync(id, cancellationToken))
            throw new ClientInUseException();

        _clientRepository.Delete(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Client> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _clientRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new ClientNotFoundException();
    }

    private static ClientDto ToDto(Client client) => new(client.Id, client.Name, client.Email, client.Phone, client.Notes);
}
