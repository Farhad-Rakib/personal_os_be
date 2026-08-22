namespace Perdios.Application.Cv.Dtos;

public sealed record CreateSkillCategoryRequestDto(string Name, IReadOnlyList<string> Skills, int DisplayOrder);
