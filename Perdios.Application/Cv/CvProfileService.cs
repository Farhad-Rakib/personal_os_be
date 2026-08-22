using Perdios.Application.Common.Interfaces;
using Perdios.Application.Cv.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Cv;

public sealed class CvProfileService : ICvProfileService
{
    private readonly ICvProfileRepository _cvProfileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CvProfileService(ICvProfileRepository cvProfileRepository, IUnitOfWork unitOfWork)
    {
        _cvProfileRepository = cvProfileRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CvProfileDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _cvProfileRepository.GetAsync(cancellationToken);
        return ToDto(profile);
    }

    public async Task<CvProfileDto> UpdateAsync(UpdateCvProfileRequestDto request, CancellationToken cancellationToken = default)
    {
        var profile = await _cvProfileRepository.GetAsync(cancellationToken);

        if (profile is null)
        {
            profile = new CvProfile
            {
                FullName = request.FullName,
                Title = request.Title,
                Bio = request.Bio,
                ResumeUrl = request.ResumeUrl
            };
            await _cvProfileRepository.AddAsync(profile, cancellationToken);
        }
        else
        {
            profile.FullName = request.FullName;
            profile.Title = request.Title;
            profile.Bio = request.Bio;
            profile.ResumeUrl = request.ResumeUrl;
            _cvProfileRepository.Update(profile);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(profile);
    }

    private static CvProfileDto ToDto(CvProfile? profile) => new(
        profile?.FullName ?? string.Empty,
        profile?.Title ?? string.Empty,
        profile?.Bio ?? string.Empty,
        profile?.ResumeUrl);
}
