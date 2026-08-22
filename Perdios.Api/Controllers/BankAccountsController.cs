using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.BankAccounts;
using Perdios.Application.BankAccounts.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class BankAccountsController : ControllerBase
{
    private readonly IBankAccountService _bankAccountService;
    private readonly IValidator<CreateBankAccountRequestDto> _createValidator;
    private readonly IValidator<UpdateBankAccountRequestDto> _updateValidator;
    private readonly IValidator<UpdateBalanceRequestDto> _updateBalanceValidator;

    public BankAccountsController(
        IBankAccountService bankAccountService,
        IValidator<CreateBankAccountRequestDto> createValidator,
        IValidator<UpdateBankAccountRequestDto> updateValidator,
        IValidator<UpdateBalanceRequestDto> updateBalanceValidator)
    {
        _bankAccountService = bankAccountService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _updateBalanceValidator = updateBalanceValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.BankAccountsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<BankAccountDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var accounts = await _bankAccountService.GetAllAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<BankAccountDto>>.SuccessResponse(accounts, "Bank accounts retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.BankAccountsRead)]
    [ProducesResponseType(typeof(ApiResponse<BankAccountDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var account = await _bankAccountService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<BankAccountDto>.SuccessResponse(account, "Bank account retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.BankAccountsCreate)]
    [ProducesResponseType(typeof(ApiResponse<BankAccountDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateBankAccountRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var account = await _bankAccountService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<BankAccountDto>.SuccessResponse(account, "Bank account created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.BankAccountsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<BankAccountDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateBankAccountRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var account = await _bankAccountService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<BankAccountDto>.SuccessResponse(account, "Bank account updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.BankAccountsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _bankAccountService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Bank account deleted successfully"));
    }

    [HttpPost("{id:long}/balance")]
    [Authorize(Policy = Permissions.BankAccountsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<BankAccountDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateBalance(long id, [FromBody] UpdateBalanceRequestDto request, CancellationToken cancellationToken)
    {
        await _updateBalanceValidator.ValidateAndThrowAsync(request, cancellationToken);
        var account = await _bankAccountService.UpdateBalanceAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<BankAccountDto>.SuccessResponse(account, "Balance updated successfully"));
    }

    [HttpGet("{id:long}/balance-history")]
    [Authorize(Policy = Permissions.BankAccountsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<BalanceHistoryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBalanceHistory(long id, CancellationToken cancellationToken)
    {
        var history = await _bankAccountService.GetBalanceHistoryAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<BalanceHistoryDto>>.SuccessResponse(history, "Balance history retrieved successfully"));
    }

    [HttpPost("{id:long}/reveal-account-number")]
    [Authorize(Policy = Permissions.BankAccountsReveal)]
    [ProducesResponseType(typeof(ApiResponse<RevealAccountNumberResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status423Locked)]
    public async Task<IActionResult> RevealAccountNumber(long id, CancellationToken cancellationToken)
    {
        var result = await _bankAccountService.RevealAccountNumberAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<RevealAccountNumberResponseDto>.SuccessResponse(result, "Account number revealed successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
