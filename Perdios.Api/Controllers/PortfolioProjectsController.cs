using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.PortfolioProjects;
using Perdios.Application.PortfolioProjects.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class PortfolioProjectsController : ControllerBase
{
    private readonly IPortfolioProjectService _portfolioProjectService;
    private readonly IValidator<CreatePortfolioProjectRequestDto> _createValidator;
    private readonly IValidator<UpdatePortfolioProjectRequestDto> _updateValidator;

    public PortfolioProjectsController(
        IPortfolioProjectService portfolioProjectService,
        IValidator<CreatePortfolioProjectRequestDto> createValidator,
        IValidator<UpdatePortfolioProjectRequestDto> updateValidator)
    {
        _portfolioProjectService = portfolioProjectService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.PortfolioProjectsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PortfolioProjectDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var projects = await _portfolioProjectService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<PortfolioProjectDto>>.SuccessResponse(projects, "Portfolio projects retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.PortfolioProjectsRead)]
    [ProducesResponseType(typeof(ApiResponse<PortfolioProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var project = await _portfolioProjectService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<PortfolioProjectDto>.SuccessResponse(project, "Portfolio project retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.PortfolioProjectsCreate)]
    [ProducesResponseType(typeof(ApiResponse<PortfolioProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreatePortfolioProjectRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var project = await _portfolioProjectService.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<PortfolioProjectDto>.SuccessResponse(project, "Portfolio project created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.PortfolioProjectsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<PortfolioProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdatePortfolioProjectRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var project = await _portfolioProjectService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<PortfolioProjectDto>.SuccessResponse(project, "Portfolio project updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.PortfolioProjectsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _portfolioProjectService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Portfolio project deleted successfully"));
    }
}
