namespace Perdios.Application.Cv.Dtos;

public sealed record UpdateCvProfileRequestDto(string FullName, string Title, string Bio, string? ResumeUrl);
