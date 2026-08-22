namespace Perdios.Application.Cv.Dtos;

public sealed record UpdateSkillCategoryRequestDto(string Name, IReadOnlyList<string> Skills, int DisplayOrder);
