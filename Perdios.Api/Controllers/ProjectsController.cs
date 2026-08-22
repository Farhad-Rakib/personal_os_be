using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Projects;
using Perdios.Application.Projects.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IValidator<CreateProjectRequestDto> _createValidator;
    private readonly IValidator<UpdateProjectRequestDto> _updateValidator;

    public ProjectsController(
        IProjectService projectService,
        IValidator<CreateProjectRequestDto> createValidator,
        IValidator<UpdateProjectRequestDto> updateValidator)
    {
        _projectService = projectService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.ProjectsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProjectDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var projects = await _projectService.GetAllAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ProjectDto>>.SuccessResponse(projects, "Projects retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.ProjectsRead)]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var project = await _projectService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<ProjectDto>.SuccessResponse(project, "Project retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.ProjectsCreate)]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var project = await _projectService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<ProjectDto>.SuccessResponse(project, "Project created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.ProjectsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateProjectRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var project = await _projectService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<ProjectDto>.SuccessResponse(project, "Project updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.ProjectsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _projectService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Project deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
