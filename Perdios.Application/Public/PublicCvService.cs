using Perdios.Application.Common.Interfaces;
using Perdios.Application.Public.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Public;

public sealed class PublicCvService : IPublicCvService
{
    private readonly ICvProfileRepository _cvProfileRepository;
    private readonly IWorkExperienceRepository _workExperienceRepository;
    private readonly ISkillCategoryRepository _skillCategoryRepository;
    private readonly IEducationEntryRepository _educationEntryRepository;

    public PublicCvService(
        ICvProfileRepository cvProfileRepository,
        IWorkExperienceRepository workExperienceRepository,
        ISkillCategoryRepository skillCategoryRepository,
        IEducationEntryRepository educationEntryRepository)
    {
        _cvProfileRepository = cvProfileRepository;
        _workExperienceRepository = workExperienceRepository;
        _skillCategoryRepository = skillCategoryRepository;
        _educationEntryRepository = educationEntryRepository;
    }

    public async Task<PublicCvPageDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _cvProfileRepository.GetAsync(cancellationToken);
        var experience = await _workExperienceRepository.GetAllOrderedAsync(cancellationToken);
        var skills = await _skillCategoryRepository.GetAllOrderedAsync(cancellationToken);
        var education = await _educationEntryRepository.GetAllOrderedAsync(cancellationToken);

        return new PublicCvPageDto(
            new PublicCvProfileDto(
                profile?.FullName ?? string.Empty,
                profile?.Title ?? string.Empty,
                profile?.Bio ?? string.Empty,
                profile?.ResumeUrl),
            experience.Select(ToDto).ToList(),
            skills.Select(ToDto).ToList(),
            education.Select(ToDto).ToList());
    }

    private static PublicWorkExperienceDto ToDto(WorkExperience item) => new(
        item.Role,
        item.Company,
        item.Location,
        item.StartLabel,
        item.EndLabel,
        item.Description,
        SplitTags(item.TechTags));

    private static PublicSkillCategoryDto ToDto(SkillCategory item) => new(item.Name, SplitTags(item.Skills));

    private static PublicEducationEntryDto ToDto(EducationEntry item) => new(
        item.Degree,
        item.Institution,
        item.Location,
        item.StartLabel,
        item.EndLabel,
        item.Description);

    private static IReadOnlyList<string> SplitTags(string? tags) =>
        string.IsNullOrWhiteSpace(tags) ? [] : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
