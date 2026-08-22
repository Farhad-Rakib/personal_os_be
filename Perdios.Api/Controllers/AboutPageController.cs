using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.AboutPage;
using Perdios.Application.AboutPage.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

/// <summary>
/// GET has no policy beyond class-level [Authorize] — the task group only
/// names an "about-page.update" permission, so any authenticated user
/// (the single owner) can read the current content; only writing it is
/// permission-gated.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class AboutPageController : ControllerBase
{
    private readonly IAboutPageService _aboutPageService;
    private readonly IValidator<UpdateAboutPageRequestDto> _updateValidator;

    public AboutPageController(IAboutPageService aboutPageService, IValidator<UpdateAboutPageRequestDto> updateValidator)
    {
        _aboutPageService = aboutPageService;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<AboutPageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var page = await _aboutPageService.GetAsync(cancellationToken);
        return Ok(ApiResponse<AboutPageDto>.SuccessResponse(page, "About page retrieved successfully"));
    }

    [HttpPut]
    [Authorize(Policy = Permissions.AboutPageUpdate)]
    [ProducesResponseType(typeof(ApiResponse<AboutPageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromBody] UpdateAboutPageRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var page = await _aboutPageService.UpdateAsync(request, cancellationToken);
        return Ok(ApiResponse<AboutPageDto>.SuccessResponse(page, "About page updated successfully"));
    }
}
