using Perdios.Application.Cv.Dtos;

namespace Perdios.Application.Cv;

public interface ICvProfileService
{
    Task<CvProfileDto> GetAsync(CancellationToken cancellationToken = default);
    Task<CvProfileDto> UpdateAsync(UpdateCvProfileRequestDto request, CancellationToken cancellationToken = default);
}
