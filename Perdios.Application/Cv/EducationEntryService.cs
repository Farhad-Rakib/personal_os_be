using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Cv.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Cv;

public sealed class EducationEntryService : IEducationEntryService
{
    private readonly IEducationEntryRepository _educationEntryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EducationEntryService(IEducationEntryRepository educationEntryRepository, IUnitOfWork unitOfWork)
    {
        _educationEntryRepository = educationEntryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<EducationEntryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _educationEntryRepository.GetAllOrderedAsync(cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<EducationEntryDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);
        return ToDto(item);
    }

    public async Task<EducationEntryDto> CreateAsync(CreateEducationEntryRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = new EducationEntry
        {
            Degree = request.Degree,
            Institution = request.Institution,
            Location = request.Location,
            StartLabel = request.StartLabel,
            EndLabel = request.EndLabel,
            Description = request.Description,
            DisplayOrder = request.DisplayOrder
        };

        await _educationEntryRepository.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task<EducationEntryDto> UpdateAsync(long id, UpdateEducationEntryRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);

        item.Degree = request.Degree;
        item.Institution = request.Institution;
        item.Location = request.Location;
        item.StartLabel = request.StartLabel;
        item.EndLabel = request.EndLabel;
        item.Description = request.Description;
        item.DisplayOrder = request.DisplayOrder;

        _educationEntryRepository.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var item = await GetExistingAsync(id, cancellationToken);
        _educationEntryRepository.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<EducationEntry> GetExistingAsync(long id, CancellationToken cancellationToken)
    {
        return await _educationEntryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EducationEntryNotFoundException();
    }

    private static EducationEntryDto ToDto(EducationEntry item) => new(
        item.Id,
        item.Degree,
        item.Institution,
        item.Location,
        item.StartLabel,
        item.EndLabel,
        item.Description,
        item.DisplayOrder);
}
