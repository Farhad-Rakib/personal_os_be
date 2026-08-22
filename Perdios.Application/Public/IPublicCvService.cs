using Perdios.Application.Public.Dtos;

namespace Perdios.Application.Public;

public interface IPublicCvService
{
    Task<PublicCvPageDto> GetAsync(CancellationToken cancellationToken = default);
}
