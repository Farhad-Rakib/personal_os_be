namespace Perdios.Application.Projects.Dtos;

public sealed record ProjectDto(
    long Id,
    long ClientId,
    string ClientName,
    string Title,
    string? Description,
    string RateType,
    decimal Rate,
    string Status);
