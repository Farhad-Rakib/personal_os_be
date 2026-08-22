using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.FinanceReports;
using Perdios.Application.FinanceReports.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class FinanceReportsController : ControllerBase
{
    private readonly IFinanceReportService _financeReportService;

    public FinanceReportsController(IFinanceReportService financeReportService)
    {
        _financeReportService = financeReportService;
    }

    [HttpGet("monthly")]
    [Authorize(Policy = Permissions.FinanceReportsRead)]
    [ProducesResponseType(typeof(ApiResponse<MonthlyReportDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMonthly([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
    {
        var report = await _financeReportService.GetMonthlyAsync(GetCurrentUserId(), year, month, cancellationToken);
        return Ok(ApiResponse<MonthlyReportDto>.SuccessResponse(report, "Monthly report retrieved successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
