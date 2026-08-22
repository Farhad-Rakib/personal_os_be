using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Security;
using Perdios.Application.Tasks;
using Perdios.Application.Tasks.Dtos;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class TaskItemsController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;
    private readonly IValidator<CreateTaskItemRequestDto> _createValidator;
    private readonly IValidator<UpdateTaskItemRequestDto> _updateValidator;

    public TaskItemsController(
        ITaskItemService taskItemService,
        IValidator<CreateTaskItemRequestDto> createValidator,
        IValidator<UpdateTaskItemRequestDto> updateValidator)
    {
        _taskItemService = taskItemService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.TasksRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<TaskItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var items = await _taskItemService.GetAllAsync(GetCurrentUserId(), status, priority, from, to, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<TaskItemDto>>.SuccessResponse(items, "Tasks retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.TasksRead)]
    [ProducesResponseType(typeof(ApiResponse<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await _taskItemService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<TaskItemDto>.SuccessResponse(item, "Task retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.TasksCreate)]
    [ProducesResponseType(typeof(ApiResponse<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateTaskItemRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _taskItemService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<TaskItemDto>.SuccessResponse(item, "Task created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.TasksUpdate)]
    [ProducesResponseType(typeof(ApiResponse<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateTaskItemRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var item = await _taskItemService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<TaskItemDto>.SuccessResponse(item, "Task updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.TasksDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _taskItemService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Task deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
