using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Investments;
using Perdios.Application.Investments.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

/// <summary>
/// The task group's Tasks section names a separate "PortfolioSummaryController,"
/// but its own endpoint table places the summary at
/// <c>GET /api/v1/Investments/portfolio-summary</c> — under this
/// controller's own [controller] route, not a distinct "PortfolioSummary"
/// one. Followed the literal, testable endpoint table over the prose
/// naming (see decisions.md, task-group-06).
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class InvestmentsController : ControllerBase
{
    private readonly IInvestmentService _investmentService;
    private readonly IValidator<CreateInvestmentRequestDto> _createValidator;
    private readonly IValidator<UpdateInvestmentRequestDto> _updateValidator;
    private readonly IValidator<UpdateCurrentPriceRequestDto> _updateCurrentPriceValidator;

    public InvestmentsController(
        IInvestmentService investmentService,
        IValidator<CreateInvestmentRequestDto> createValidator,
        IValidator<UpdateInvestmentRequestDto> updateValidator,
        IValidator<UpdateCurrentPriceRequestDto> updateCurrentPriceValidator)
    {
        _investmentService = investmentService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _updateCurrentPriceValidator = updateCurrentPriceValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.InvestmentsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<InvestmentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? type, CancellationToken cancellationToken)
    {
        var investments = await _investmentService.GetAllAsync(GetCurrentUserId(), type, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<InvestmentDto>>.SuccessResponse(investments, "Investments retrieved successfully"));
    }

    [HttpGet("portfolio-summary")]
    [Authorize(Policy = Permissions.InvestmentsRead)]
    [ProducesResponseType(typeof(ApiResponse<PortfolioSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPortfolioSummary(CancellationToken cancellationToken)
    {
        var summary = await _investmentService.GetPortfolioSummaryAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<PortfolioSummaryDto>.SuccessResponse(summary, "Portfolio summary retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.InvestmentsRead)]
    [ProducesResponseType(typeof(ApiResponse<InvestmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var investment = await _investmentService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<InvestmentDto>.SuccessResponse(investment, "Investment retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.InvestmentsCreate)]
    [ProducesResponseType(typeof(ApiResponse<InvestmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateInvestmentRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var investment = await _investmentService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<InvestmentDto>.SuccessResponse(investment, "Investment created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.InvestmentsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<InvestmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateInvestmentRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var investment = await _investmentService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<InvestmentDto>.SuccessResponse(investment, "Investment updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.InvestmentsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _investmentService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Investment deleted successfully"));
    }

    [HttpPatch("{id:long}/current-price")]
    [Authorize(Policy = Permissions.InvestmentsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<InvestmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateCurrentPrice(long id, [FromBody] UpdateCurrentPriceRequestDto request, CancellationToken cancellationToken)
    {
        await _updateCurrentPriceValidator.ValidateAndThrowAsync(request, cancellationToken);
        var investment = await _investmentService.UpdateCurrentPriceAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<InvestmentDto>.SuccessResponse(investment, "Current price updated successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
