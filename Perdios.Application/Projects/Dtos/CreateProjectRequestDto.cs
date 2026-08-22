namespace Perdios.Application.Projects.Dtos;

public sealed record CreateProjectRequestDto(
    long ClientId,
    string Title,
    string? Description,
    string RateType,
    decimal Rate,
    string Status);
