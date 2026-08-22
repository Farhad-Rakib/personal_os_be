using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Clients;
using Perdios.Application.Clients.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;
    private readonly IValidator<CreateClientRequestDto> _createValidator;
    private readonly IValidator<UpdateClientRequestDto> _updateValidator;

    public ClientsController(
        IClientService clientService,
        IValidator<CreateClientRequestDto> createValidator,
        IValidator<UpdateClientRequestDto> updateValidator)
    {
        _clientService = clientService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.ClientsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ClientDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var clients = await _clientService.GetAllAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ClientDto>>.SuccessResponse(clients, "Clients retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.ClientsRead)]
    [ProducesResponseType(typeof(ApiResponse<ClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var client = await _clientService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<ClientDto>.SuccessResponse(client, "Client retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.ClientsCreate)]
    [ProducesResponseType(typeof(ApiResponse<ClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateClientRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var client = await _clientService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<ClientDto>.SuccessResponse(client, "Client created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.ClientsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<ClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateClientRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var client = await _clientService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<ClientDto>.SuccessResponse(client, "Client updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.ClientsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _clientService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Client deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
