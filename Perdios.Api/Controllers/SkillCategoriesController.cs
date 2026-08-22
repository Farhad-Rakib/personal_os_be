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
public sealed class SkillCategoriesController : ControllerBase
{
    private readonly ISkillCategoryService _skillCategoryService;
    private readonly IValidator<CreateSkillCategoryRequestDto> _createValidator;
    private readonly IValidator<UpdateSkillCategoryRequestDto> _updateValidator;

    public SkillCategoriesController(
        ISkillCategoryService skillCategoryService,
        IValidator<CreateSkillCategoryRequestDto> createValidator,
        IValidator<UpdateSkillCategoryRequestDto> updateValidator)
    {
        _skillCategoryService = skillCategoryService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<SkillCategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await _skillCategoryService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<SkillCategoryDto>>.SuccessResponse(items, "Skill categories retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<SkillCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await _skillCategoryService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<SkillCategoryDto>.SuccessResponse(item, "Skill category retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse<SkillCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateSkillCategoryRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _skillCategoryService.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<SkillCategoryDto>.SuccessResponse(item, "Skill category created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse<SkillCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateSkillCategoryRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _skillCategoryService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<SkillCategoryDto>.SuccessResponse(item, "Skill category updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _skillCategoryService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Skill category deleted successfully"));
    }
}
