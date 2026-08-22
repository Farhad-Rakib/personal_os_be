namespace Perdios.Application.Projects.Dtos;

public sealed record UpdateProjectRequestDto(
    long ClientId,
    string Title,
    string? Description,
    string RateType,
    decimal Rate,
    string Status);
