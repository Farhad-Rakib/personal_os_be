using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Cv;
using Perdios.Application.Cv.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

/// <summary>
/// GET has no policy beyond class-level [Authorize] — mirrors
/// AboutPageController: only "cv.update" is permission-gated, any
/// authenticated user (the single owner) can read the current content.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class CvProfileController : ControllerBase
{
    private readonly ICvProfileService _cvProfileService;
    private readonly IValidator<UpdateCvProfileRequestDto> _updateValidator;

    public CvProfileController(ICvProfileService cvProfileService, IValidator<UpdateCvProfileRequestDto> updateValidator)
    {
        _cvProfileService = cvProfileService;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CvProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var profile = await _cvProfileService.GetAsync(cancellationToken);
        return Ok(ApiResponse<CvProfileDto>.SuccessResponse(profile, "CV profile retrieved successfully"));
    }

    [HttpPut]
    [Authorize(Policy = Permissions.CvUpdate)]
    [ProducesResponseType(typeof(ApiResponse<CvProfileDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] UpdateCvProfileRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var profile = await _cvProfileService.UpdateAsync(request, cancellationToken);
        return Ok(ApiResponse<CvProfileDto>.SuccessResponse(profile, "CV profile updated successfully"));
    }
}
