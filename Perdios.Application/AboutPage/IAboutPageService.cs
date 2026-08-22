using Perdios.Application.AboutPage.Dtos;

namespace Perdios.Application.AboutPage;

public interface IAboutPageService
{
    Task<AboutPageDto> GetAsync(CancellationToken cancellationToken = default);
    Task<AboutPageDto> UpdateAsync(UpdateAboutPageRequestDto request, CancellationToken cancellationToken = default);
}
