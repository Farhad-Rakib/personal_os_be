namespace Perdios.Application.Cv.Dtos;

public sealed record SkillCategoryDto(long Id, string Name, IReadOnlyList<string> Skills, int DisplayOrder);
