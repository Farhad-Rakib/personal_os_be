using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Cv;
using Perdios.Application.Cv.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

/// <summary>GET has no extra policy beyond class-level [Authorize] — mirrors CvProfileController; only writes are permission-gated.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class WorkExperiencesController : ControllerBase
{
    private readonly IWorkExperienceService _workExperienceService;
    private readonly IValidator<CreateWorkExperienceRequestDto> _createValidator;
    private readonly IValidator<UpdateWorkExperienceRequestDto> _updateValidator;

    public WorkExperiencesController(
        IWorkExperienceService workExperienceService,
        IValidator<CreateWorkExperienceRequestDto> createValidator,
        IValidator<UpdateWorkExperienceRequestDto> updateValidator)
    {
        _workExperienceService = workExperienceService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<WorkExperienceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await _workExperienceService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<WorkExperienceDto>>.SuccessResponse(items, "Work experience retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<WorkExperienceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await _workExperienceService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<WorkExperienceDto>.SuccessResponse(item, "Work experience retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse<WorkExperienceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateWorkExperienceRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _workExperienceService.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<WorkExperienceDto>.SuccessResponse(item, "Work experience created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse<WorkExperienceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateWorkExperienceRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _workExperienceService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<WorkExperienceDto>.SuccessResponse(item, "Work experience updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _workExperienceService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Work experience deleted successfully"));
    }
}
