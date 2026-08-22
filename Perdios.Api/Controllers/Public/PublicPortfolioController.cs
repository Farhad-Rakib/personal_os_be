using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Public;
using Perdios.Application.Public.Dtos;

namespace Perdios.Api.Controllers.Public;

/// <summary>
/// Public, anonymous surface for the portfolio and about page — see
/// PublicBlogController's remarks on why [AllowAnonymous] is explicit
/// here rather than implied by omission.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public")]
public sealed class PublicPortfolioController : ControllerBase
{
    private readonly IPublicPortfolioService _publicPortfolioService;
    private readonly IPublicAboutService _publicAboutService;
    private readonly IPublicCvService _publicCvService;

    public PublicPortfolioController(
        IPublicPortfolioService publicPortfolioService,
        IPublicAboutService publicAboutService,
        IPublicCvService publicCvService)
    {
        _publicPortfolioService = publicPortfolioService;
        _publicAboutService = publicAboutService;
        _publicCvService = publicCvService;
    }

    [HttpGet("portfolio-projects")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PublicPortfolioProjectDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPortfolioProjects(CancellationToken cancellationToken)
    {
        var projects = await _publicPortfolioService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<PublicPortfolioProjectDto>>.SuccessResponse(projects, "Portfolio projects retrieved successfully"));
    }

    [HttpGet("about")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PublicAboutPageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAbout(CancellationToken cancellationToken)
    {
        var about = await _publicAboutService.GetAsync(cancellationToken);
        return Ok(ApiResponse<PublicAboutPageDto>.SuccessResponse(about, "About page retrieved successfully"));
    }

    [HttpGet("cv")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PublicCvPageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCv(CancellationToken cancellationToken)
    {
        var cv = await _publicCvService.GetAsync(cancellationToken);
        return Ok(ApiResponse<PublicCvPageDto>.SuccessResponse(cv, "CV retrieved successfully"));
    }
}
