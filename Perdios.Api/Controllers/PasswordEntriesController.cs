using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.PasswordEntries;
using Perdios.Application.PasswordEntries.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class PasswordEntriesController : ControllerBase
{
    private readonly IPasswordEntryService _passwordEntryService;
    private readonly IPasswordGeneratorService _passwordGeneratorService;
    private readonly IValidator<CreatePasswordEntryRequestDto> _createValidator;
    private readonly IValidator<UpdatePasswordEntryRequestDto> _updateValidator;
    private readonly IValidator<GeneratePasswordRequestDto> _generateValidator;

    public PasswordEntriesController(
        IPasswordEntryService passwordEntryService,
        IPasswordGeneratorService passwordGeneratorService,
        IValidator<CreatePasswordEntryRequestDto> createValidator,
        IValidator<UpdatePasswordEntryRequestDto> updateValidator,
        IValidator<GeneratePasswordRequestDto> generateValidator)
    {
        _passwordEntryService = passwordEntryService;
        _passwordGeneratorService = passwordGeneratorService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _generateValidator = generateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.PasswordEntriesRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PasswordEntryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? category, CancellationToken cancellationToken)
    {
        var entries = await _passwordEntryService.GetAllAsync(GetCurrentUserId(), search, category, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<PasswordEntryDto>>.SuccessResponse(entries, "Password entries retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.PasswordEntriesRead)]
    [ProducesResponseType(typeof(ApiResponse<PasswordEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var entry = await _passwordEntryService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<PasswordEntryDto>.SuccessResponse(entry, "Password entry retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.PasswordEntriesCreate)]
    [ProducesResponseType(typeof(ApiResponse<PasswordEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreatePasswordEntryRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var entry = await _passwordEntryService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<PasswordEntryDto>.SuccessResponse(entry, "Password entry created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.PasswordEntriesUpdate)]
    [ProducesResponseType(typeof(ApiResponse<PasswordEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdatePasswordEntryRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var entry = await _passwordEntryService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<PasswordEntryDto>.SuccessResponse(entry, "Password entry updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.PasswordEntriesDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _passwordEntryService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Password entry deleted successfully"));
    }

    [HttpPost("{id:long}/reveal")]
    [Authorize(Policy = Permissions.PasswordEntriesReveal)]
    [ProducesResponseType(typeof(ApiResponse<RevealPasswordResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status423Locked)]
    public async Task<IActionResult> Reveal(long id, CancellationToken cancellationToken)
    {
        var result = await _passwordEntryService.RevealAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<RevealPasswordResponseDto>.SuccessResponse(result, "Password revealed successfully"));
    }

    [HttpPost("generate")]
    [ProducesResponseType(typeof(ApiResponse<GeneratePasswordResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Generate([FromBody] GeneratePasswordRequestDto request, CancellationToken cancellationToken)
    {
        await _generateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var password = _passwordGeneratorService.Generate(request);
        return Ok(ApiResponse<GeneratePasswordResponseDto>.SuccessResponse(new GeneratePasswordResponseDto(password), "Password generated successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
