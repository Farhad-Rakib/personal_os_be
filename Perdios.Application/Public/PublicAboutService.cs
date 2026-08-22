using Perdios.Application.Common.Interfaces;
using Perdios.Application.Public.Dtos;

namespace Perdios.Application.Public;

public sealed class PublicAboutService : IPublicAboutService
{
    private readonly IAboutPageContentRepository _aboutPageContentRepository;

    public PublicAboutService(IAboutPageContentRepository aboutPageContentRepository)
    {
        _aboutPageContentRepository = aboutPageContentRepository;
    }

    public async Task<PublicAboutPageDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var content = await _aboutPageContentRepository.GetAsync(cancellationToken);
        return new PublicAboutPageDto(content?.Content ?? string.Empty);
    }
}
