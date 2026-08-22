using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Cards;
using Perdios.Application.Cards.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class CardsController : ControllerBase
{
    private readonly ICardService _cardService;
    private readonly IValidator<CreateCardRequestDto> _createValidator;
    private readonly IValidator<UpdateCardRequestDto> _updateValidator;
    private readonly IValidator<RevealCardFieldRequestDto> _revealValidator;

    public CardsController(
        ICardService cardService,
        IValidator<CreateCardRequestDto> createValidator,
        IValidator<UpdateCardRequestDto> updateValidator,
        IValidator<RevealCardFieldRequestDto> revealValidator)
    {
        _cardService = cardService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _revealValidator = revealValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.CardsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CardDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var cards = await _cardService.GetAllAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CardDto>>.SuccessResponse(cards, "Cards retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.CardsRead)]
    [ProducesResponseType(typeof(ApiResponse<CardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var card = await _cardService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<CardDto>.SuccessResponse(card, "Card retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.CardsCreate)]
    [ProducesResponseType(typeof(ApiResponse<CardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateCardRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var card = await _cardService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<CardDto>.SuccessResponse(card, "Card created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.CardsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<CardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateCardRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var card = await _cardService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<CardDto>.SuccessResponse(card, "Card updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.CardsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _cardService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Card deleted successfully"));
    }

    [HttpPost("{id:long}/reveal")]
    [Authorize(Policy = Permissions.CardsReveal)]
    [ProducesResponseType(typeof(ApiResponse<RevealCardFieldResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status423Locked)]
    public async Task<IActionResult> Reveal(long id, [FromBody] RevealCardFieldRequestDto request, CancellationToken cancellationToken)
    {
        await _revealValidator.ValidateAndThrowAsync(request, cancellationToken);
        var result = await _cardService.RevealAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<RevealCardFieldResponseDto>.SuccessResponse(result, "Card field revealed successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
