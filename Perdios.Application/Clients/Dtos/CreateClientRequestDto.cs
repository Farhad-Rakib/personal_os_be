namespace Perdios.Application.Clients.Dtos;

public sealed record CreateClientRequestDto(string Name, string? Email, string? Phone, string? Notes);
