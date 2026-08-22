using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Cv.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Cv;

public sealed class WorkExperienceService : IWorkExperienceService
{
    private readonly IWorkExperienceRepository _workExperienceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public WorkExperienceService(IWorkExperienceRepository workExperienceRepository, IUnitOfWork unitOfWork)
    {
        _workExperienceRepository = workExperienceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<WorkExperienceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _workExperienceRepository.GetAllOrderedAsync(cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<WorkExperienceDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);
        return ToDto(item);
    }

    public async Task<WorkExperienceDto> CreateAsync(CreateWorkExperienceRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = new WorkExperience
        {
            Role = request.Role,
            Company = request.Company,
            Location = request.Location,
            StartLabel = request.StartLabel,
            EndLabel = request.EndLabel,
            Description = request.Description,
            TechTags = JoinTags(request.TechTags),
            DisplayOrder = request.DisplayOrder
        };

        await _workExperienceRepository.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task<WorkExperienceDto> UpdateAsync(long id, UpdateWorkExperienceRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);

        item.Role = request.Role;
        item.Company = request.Company;
        item.Location = request.Location;
        item.StartLabel = request.StartLabel;
        item.EndLabel = request.EndLabel;
        item.Description = request.Description;
        item.TechTags = JoinTags(request.TechTags);
        item.DisplayOrder = request.DisplayOrder;

        _workExperienceRepository.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);
        _workExperienceRepository.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<WorkExperience> GetExistingAsync(long id, CancellationToken cancellationToken)
    {
        return await _workExperienceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new WorkExperienceNotFoundException();
    }

    private static string? JoinTags(IReadOnlyList<string>? tags) =>
        tags is null || tags.Count == 0 ? null : string.Join(',', tags.Select(t => t.Trim()).Where(t => t.Length > 0));

    private static IReadOnlyList<string> SplitTags(string? tags) =>
        string.IsNullOrWhiteSpace(tags) ? [] : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static WorkExperienceDto ToDto(WorkExperience item) => new(
        item.Id,
        item.Role,
        item.Company,
        item.Location,
        item.StartLabel,
        item.EndLabel,
        item.Description,
        SplitTags(item.TechTags),
        item.DisplayOrder);
}
