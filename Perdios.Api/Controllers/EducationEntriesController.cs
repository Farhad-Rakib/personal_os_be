using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Cv;
using Perdios.Application.Cv.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class EducationEntriesController : ControllerBase
{
    private readonly IEducationEntryService _educationEntryService;
    private readonly IValidator<CreateEducationEntryRequestDto> _createValidator;
    private readonly IValidator<UpdateEducationEntryRequestDto> _updateValidator;

    public EducationEntriesController(
        IEducationEntryService educationEntryService,
        IValidator<CreateEducationEntryRequestDto> createValidator,
        IValidator<UpdateEducationEntryRequestDto> updateValidator)
    {
        _educationEntryService = educationEntryService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<EducationEntryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await _educationEntryService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<EducationEntryDto>>.SuccessResponse(items, "Education entries retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<EducationEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await _educationEntryService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<EducationEntryDto>.SuccessResponse(item, "Education entry retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse<EducationEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateEducationEntryRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _educationEntryService.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<EducationEntryDto>.SuccessResponse(item, "Education entry created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse<EducationEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateEducationEntryRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _educationEntryService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<EducationEntryDto>.SuccessResponse(item, "Education entry updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _educationEntryService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Education entry deleted successfully"));
    }
}
