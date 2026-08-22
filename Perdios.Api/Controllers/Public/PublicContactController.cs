using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Contact.Dtos;
using Perdios.Application.Public;

namespace Perdios.Api.Controllers.Public;

/// <summary>
/// Public, anonymous surface for the contact form — see
/// PublicBlogController's remarks on why [AllowAnonymous] is explicit
/// here. Write, not read: the only anonymous POST among the Public
/// controllers, so it's the one surface that needs input validation
/// against abuse (length caps in the validator) since anyone can call it.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/contact")]
public sealed class PublicContactController : ControllerBase
{
    private readonly IPublicContactService _publicContactService;
    private readonly IValidator<SubmitContactMessageRequestDto> _validator;

    public PublicContactController(IPublicContactService publicContactService, IValidator<SubmitContactMessageRequestDto> validator)
    {
        _publicContactService = publicContactService;
        _validator = validator;
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Submit([FromBody] SubmitContactMessageRequestDto request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        await _publicContactService.SubmitAsync(request, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Message sent successfully"));
    }
}
