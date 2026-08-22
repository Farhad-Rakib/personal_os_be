using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.FinanceCategories;
using Perdios.Application.FinanceCategories.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class FinanceCategoriesController : ControllerBase
{
    private readonly IFinanceCategoryService _financeCategoryService;
    private readonly IValidator<CreateFinanceCategoryRequestDto> _createValidator;
    private readonly IValidator<UpdateFinanceCategoryRequestDto> _updateValidator;

    public FinanceCategoriesController(
        IFinanceCategoryService financeCategoryService,
        IValidator<CreateFinanceCategoryRequestDto> createValidator,
        IValidator<UpdateFinanceCategoryRequestDto> updateValidator)
    {
        _financeCategoryService = financeCategoryService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.FinanceCategoriesRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<FinanceCategoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var categories = await _financeCategoryService.GetAllAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<FinanceCategoryDto>>.SuccessResponse(categories, "Finance categories retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.FinanceCategoriesCreate)]
    [ProducesResponseType(typeof(ApiResponse<FinanceCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateFinanceCategoryRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var category = await _financeCategoryService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<FinanceCategoryDto>.SuccessResponse(category, "Finance category created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.FinanceCategoriesUpdate)]
    [ProducesResponseType(typeof(ApiResponse<FinanceCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateFinanceCategoryRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var category = await _financeCategoryService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<FinanceCategoryDto>.SuccessResponse(category, "Finance category updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.FinanceCategoriesDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _financeCategoryService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Finance category deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
