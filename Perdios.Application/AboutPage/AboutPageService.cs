using Perdios.Application.AboutPage.Dtos;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.AboutPage;

public sealed class AboutPageService : IAboutPageService
{
    private readonly IAboutPageContentRepository _aboutPageContentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AboutPageService(IAboutPageContentRepository aboutPageContentRepository, IUnitOfWork unitOfWork)
    {
        _aboutPageContentRepository = aboutPageContentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AboutPageDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var content = await _aboutPageContentRepository.GetAsync(cancellationToken);
        return new AboutPageDto(content?.Content ?? string.Empty);
    }

    public async Task<AboutPageDto> UpdateAsync(UpdateAboutPageRequestDto request, CancellationToken cancellationToken = default)
    {
        var content = await _aboutPageContentRepository.GetAsync(cancellationToken);

        if (content is null)
        {
            content = new AboutPageContent { Content = request.Content };
            await _aboutPageContentRepository.AddAsync(content, cancellationToken);
        }
        else
        {
            content.Content = request.Content;
            _aboutPageContentRepository.Update(content);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AboutPageDto(content.Content);
    }
}
