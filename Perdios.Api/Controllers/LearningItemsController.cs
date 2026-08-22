using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.LearningItems;
using Perdios.Application.LearningItems.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class LearningItemsController : ControllerBase
{
    private readonly ILearningItemService _learningItemService;
    private readonly IValidator<CreateLearningItemRequestDto> _createValidator;
    private readonly IValidator<UpdateLearningItemRequestDto> _updateValidator;
    private readonly IValidator<AddProgressNoteRequestDto> _addNoteValidator;

    public LearningItemsController(
        ILearningItemService learningItemService,
        IValidator<CreateLearningItemRequestDto> createValidator,
        IValidator<UpdateLearningItemRequestDto> updateValidator,
        IValidator<AddProgressNoteRequestDto> addNoteValidator)
    {
        _learningItemService = learningItemService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _addNoteValidator = addNoteValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.LearningItemsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<LearningItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] string? type, CancellationToken cancellationToken)
    {
        var items = await _learningItemService.GetAllAsync(GetCurrentUserId(), status, type, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<LearningItemDto>>.SuccessResponse(items, "Learning items retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.LearningItemsRead)]
    [ProducesResponseType(typeof(ApiResponse<LearningItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await _learningItemService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<LearningItemDto>.SuccessResponse(item, "Learning item retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.LearningItemsCreate)]
    [ProducesResponseType(typeof(ApiResponse<LearningItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateLearningItemRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _learningItemService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<LearningItemDto>.SuccessResponse(item, "Learning item created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.LearningItemsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<LearningItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateLearningItemRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _learningItemService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<LearningItemDto>.SuccessResponse(item, "Learning item updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.LearningItemsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _learningItemService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Learning item deleted successfully"));
    }

    [HttpGet("{id:long}/notes")]
    [Authorize(Policy = Permissions.LearningItemsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<LearningProgressNoteDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotes(long id, CancellationToken cancellationToken)
    {
        var notes = await _learningItemService.GetNotesAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<LearningProgressNoteDto>>.SuccessResponse(notes, "Progress notes retrieved successfully"));
    }

    [HttpPost("{id:long}/notes")]
    [Authorize(Policy = Permissions.LearningItemsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<LearningProgressNoteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddNote(long id, [FromBody] AddProgressNoteRequestDto request, CancellationToken cancellationToken)
    {
        await _addNoteValidator.ValidateAndThrowAsync(request, cancellationToken);
        var note = await _learningItemService.AddNoteAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<LearningProgressNoteDto>.SuccessResponse(note, "Progress note added successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
