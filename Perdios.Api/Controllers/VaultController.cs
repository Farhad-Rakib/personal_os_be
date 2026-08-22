using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Vault;
using Perdios.Application.Vault.Dtos;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class VaultController : ControllerBase
{
    private readonly IVaultService _vaultService;
    private readonly IValidator<VaultSetupRequestDto> _setupValidator;
    private readonly IValidator<VaultUnlockRequestDto> _unlockValidator;
    private readonly IValidator<VaultChangePinRequestDto> _changePinValidator;

    public VaultController(
        IVaultService vaultService,
        IValidator<VaultSetupRequestDto> setupValidator,
        IValidator<VaultUnlockRequestDto> unlockValidator,
        IValidator<VaultChangePinRequestDto> changePinValidator)
    {
        _vaultService = vaultService;
        _setupValidator = setupValidator;
        _unlockValidator = unlockValidator;
        _changePinValidator = changePinValidator;
    }

    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiResponse<VaultStatusDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
    {
        var status = await _vaultService.GetStatusAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<VaultStatusDto>.SuccessResponse(status, "Vault status retrieved successfully"));
    }

    [HttpPost("setup")]
    [ProducesResponseType(typeof(ApiResponse<VaultUnlockResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Setup([FromBody] VaultSetupRequestDto request, CancellationToken cancellationToken)
    {
        await _setupValidator.ValidateAndThrowAsync(request, cancellationToken);
        var result = await _vaultService.SetupAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<VaultUnlockResultDto>.SuccessResponse(result, "Vault set up successfully"));
    }

    [HttpPost("unlock")]
    [ProducesResponseType(typeof(ApiResponse<VaultUnlockResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Unlock([FromBody] VaultUnlockRequestDto request, CancellationToken cancellationToken)
    {
        await _unlockValidator.ValidateAndThrowAsync(request, cancellationToken);
        var result = await _vaultService.UnlockAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<VaultUnlockResultDto>.SuccessResponse(result, "Vault unlocked successfully"));
    }

    [HttpPost("lock")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Lock(CancellationToken cancellationToken)
    {
        await _vaultService.LockAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Vault locked successfully"));
    }

    [HttpPost("change-pin")]
    [ProducesResponseType(typeof(ApiResponse<VaultUnlockResultDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePin([FromBody] VaultChangePinRequestDto request, CancellationToken cancellationToken)
    {
        await _changePinValidator.ValidateAndThrowAsync(request, cancellationToken);
        var result = await _vaultService.ChangePinAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<VaultUnlockResultDto>.SuccessResponse(result, "Vault PIN changed successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
