using Perdios.Application.Public.Dtos;

namespace Perdios.Application.Public;

public interface IPublicAboutService
{
    Task<PublicAboutPageDto> GetAsync(CancellationToken cancellationToken = default);
}
