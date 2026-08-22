using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Cv.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Cv;

public sealed class SkillCategoryService : ISkillCategoryService
{
    private readonly ISkillCategoryRepository _skillCategoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SkillCategoryService(ISkillCategoryRepository skillCategoryRepository, IUnitOfWork unitOfWork)
    {
        _skillCategoryRepository = skillCategoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<SkillCategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _skillCategoryRepository.GetAllOrderedAsync(cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<SkillCategoryDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);
        return ToDto(item);
    }

    public async Task<SkillCategoryDto> CreateAsync(CreateSkillCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = new SkillCategory
        {
            Name = request.Name,
            Skills = JoinTags(request.Skills),
            DisplayOrder = request.DisplayOrder
        };

        await _skillCategoryRepository.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task<SkillCategoryDto> UpdateAsync(long id, UpdateSkillCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);

        item.Name = request.Name;
        item.Skills = JoinTags(request.Skills);
        item.DisplayOrder = request.DisplayOrder;

        _skillCategoryRepository.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);
        _skillCategoryRepository.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<SkillCategory> GetExistingAsync(long id, CancellationToken cancellationToken)
    {
        return await _skillCategoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new SkillCategoryNotFoundException();
    }

    private static string JoinTags(IReadOnlyList<string> skills) =>
        string.Join(',', skills.Select(t => t.Trim()).Where(t => t.Length > 0));

    private static IReadOnlyList<string> SplitTags(string skills) =>
        string.IsNullOrWhiteSpace(skills) ? [] : skills.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static SkillCategoryDto ToDto(SkillCategory item) => new(
        item.Id,
        item.Name,
        SplitTags(item.Skills),
        item.DisplayOrder);
}
