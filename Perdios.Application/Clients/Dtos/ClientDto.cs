namespace Perdios.Application.Clients.Dtos;

public sealed record ClientDto(long Id, string Name, string? Email, string? Phone, string? Notes);
