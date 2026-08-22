using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Projects.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Projects;

public sealed class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectService(IProjectRepository projectRepository, IClientRepository clientRepository, IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return projects.Select(p => ToDto(p)).ToList();
    }

    public async Task<ProjectDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var project = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(long userId, CreateProjectRequestDto request, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdForUserAsync(request.ClientId, userId, cancellationToken)
            ?? throw new ClientNotFoundException();

        var project = new Project
        {
            UserId = userId,
            ClientId = request.ClientId,
            Title = request.Title,
            Description = request.Description,
            RateType = request.RateType,
            Rate = request.Rate,
            Status = request.Status
        };

        await _projectRepository.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(project, client);
    }

    public async Task<ProjectDto> UpdateAsync(long userId, long id, UpdateProjectRequestDto request, CancellationToken cancellationToken = default)
    {
        var project = await GetOwnedAsync(userId, id, cancellationToken);
        var client = await _clientRepository.GetByIdForUserAsync(request.ClientId, userId, cancellationToken)
            ?? throw new ClientNotFoundException();

        project.ClientId = request.ClientId;
        project.Title = request.Title;
        project.Description = request.Description;
        project.RateType = request.RateType;
        project.Rate = request.Rate;
        project.Status = request.Status;

        _projectRepository.Update(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(project, client);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var project = await GetOwnedAsync(userId, id, cancellationToken);

        _projectRepository.Delete(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Project> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _projectRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new ProjectNotFoundException();
    }

    private static ProjectDto ToDto(Project project, Client? client = null) => new(
        project.Id,
        project.ClientId,
        (client ?? project.Client)?.Name ?? string.Empty,
        project.Title,
        project.Description,
        project.RateType,
        project.Rate,
        project.Status);
}
