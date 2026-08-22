namespace Perdios.Application.Cv.Dtos;

public sealed record CreateWorkExperienceRequestDto(
    string Role,
    string Company,
    string? Location,
    string StartLabel,
    string? EndLabel,
    string? Description,
    IReadOnlyList<string>? TechTags,
    int DisplayOrder);
