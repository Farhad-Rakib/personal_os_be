using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.FinanceTransactions;
using Perdios.Application.FinanceTransactions.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class FinanceTransactionsController : ControllerBase
{
    private readonly IFinanceTransactionService _financeTransactionService;
    private readonly IValidator<CreateFinanceTransactionRequestDto> _createValidator;
    private readonly IValidator<UpdateFinanceTransactionRequestDto> _updateValidator;

    public FinanceTransactionsController(
        IFinanceTransactionService financeTransactionService,
        IValidator<CreateFinanceTransactionRequestDto> createValidator,
        IValidator<UpdateFinanceTransactionRequestDto> updateValidator)
    {
        _financeTransactionService = financeTransactionService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.FinanceTransactionsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<FinanceTransactionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] long? categoryId, [FromQuery] string? type, CancellationToken cancellationToken)
    {
        var transactions = await _financeTransactionService.GetAllAsync(GetCurrentUserId(), from, to, categoryId, type, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<FinanceTransactionDto>>.SuccessResponse(transactions, "Transactions retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.FinanceTransactionsCreate)]
    [ProducesResponseType(typeof(ApiResponse<FinanceTransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateFinanceTransactionRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var transaction = await _financeTransactionService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<FinanceTransactionDto>.SuccessResponse(transaction, "Transaction created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.FinanceTransactionsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<FinanceTransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateFinanceTransactionRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var transaction = await _financeTransactionService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<FinanceTransactionDto>.SuccessResponse(transaction, "Transaction updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.FinanceTransactionsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _financeTransactionService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Transaction deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
