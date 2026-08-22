using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.RecurringTransactionTemplates;
using Perdios.Application.RecurringTransactionTemplates.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class RecurringTransactionTemplatesController : ControllerBase
{
    private readonly IRecurringTransactionTemplateService _templateService;
    private readonly IValidator<CreateRecurringTransactionTemplateRequestDto> _createValidator;
    private readonly IValidator<UpdateRecurringTransactionTemplateRequestDto> _updateValidator;

    public RecurringTransactionTemplatesController(
        IRecurringTransactionTemplateService templateService,
        IValidator<CreateRecurringTransactionTemplateRequestDto> createValidator,
        IValidator<UpdateRecurringTransactionTemplateRequestDto> updateValidator)
    {
        _templateService = templateService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.RecurringTemplatesRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<RecurringTransactionTemplateDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var templates = await _templateService.GetAllAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<RecurringTransactionTemplateDto>>.SuccessResponse(templates, "Recurring templates retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.RecurringTemplatesCreate)]
    [ProducesResponseType(typeof(ApiResponse<RecurringTransactionTemplateDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateRecurringTransactionTemplateRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var template = await _templateService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<RecurringTransactionTemplateDto>.SuccessResponse(template, "Recurring template created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.RecurringTemplatesUpdate)]
    [ProducesResponseType(typeof(ApiResponse<RecurringTransactionTemplateDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateRecurringTransactionTemplateRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var template = await _templateService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<RecurringTransactionTemplateDto>.SuccessResponse(template, "Recurring template updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.RecurringTemplatesDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _templateService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Recurring template deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
