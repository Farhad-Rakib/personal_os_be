using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv;

public interface IEducationEntryService
{
    Task<IReadOnlyList<EducationEntryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EducationEntryDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<EducationEntryDto> CreateAsync(CreateEducationEntryRequestDto request, CancellationToken cancellationToken = default);
    Task<EducationEntryDto> UpdateAsync(long id, UpdateEducationEntryRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
