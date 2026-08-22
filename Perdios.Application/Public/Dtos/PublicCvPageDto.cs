namespace Perdios.Application.Public.Dtos;

public sealed record PublicCvProfileDto(string FullName, string Title, string Bio, string? ResumeUrl);

public sealed record PublicWorkExperienceDto(
    string Role,
    string Company,
    string? Location,
    string StartLabel,
    string? EndLabel,
    string? Description,
    IReadOnlyList<string> TechTags);

public sealed record PublicSkillCategoryDto(string Name, IReadOnlyList<string> Skills);

public sealed record PublicEducationEntryDto(
    string Degree,
    string Institution,
    string? Location,
    string StartLabel,
    string? EndLabel,
    string? Description);

public sealed record PublicCvPageDto(
    PublicCvProfileDto Profile,
    IReadOnlyList<PublicWorkExperienceDto> Experience,
    IReadOnlyList<PublicSkillCategoryDto> Skills,
    IReadOnlyList<PublicEducationEntryDto> Education);
