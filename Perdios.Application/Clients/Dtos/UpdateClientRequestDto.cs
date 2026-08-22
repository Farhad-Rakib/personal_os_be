namespace Perdios.Application.Clients.Dtos;

public sealed record UpdateClientRequestDto(string Name, string? Email, string? Phone, string? Notes);
