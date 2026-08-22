namespace Perdios.Application.Cv.Dtos;

public sealed record CreateEducationEntryRequestDto(
    string Degree,
    string Institution,
    string? Location,
    string StartLabel,
    string? EndLabel,
    string? Description,
    int DisplayOrder);
