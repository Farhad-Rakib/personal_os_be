using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Contact;
using Perdios.Application.Contact.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class ContactMessagesController : ControllerBase
{
    private readonly IContactMessageService _contactMessageService;

    public ContactMessagesController(IContactMessageService contactMessageService)
    {
        _contactMessageService = contactMessageService;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.ContactMessagesRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ContactMessageDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var messages = await _contactMessageService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ContactMessageDto>>.SuccessResponse(messages, "Contact messages retrieved successfully"));
    }

    [HttpPut("{id:long}/read")]
    [Authorize(Policy = Permissions.ContactMessagesRead)]
    [ProducesResponseType(typeof(ApiResponse<ContactMessageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAsRead(long id, CancellationToken cancellationToken)
    {
        var message = await _contactMessageService.MarkAsReadAsync(id, cancellationToken);
        return Ok(ApiResponse<ContactMessageDto>.SuccessResponse(message, "Contact message marked as read"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.ContactMessagesDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _contactMessageService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Contact message deleted successfully"));
    }
}
