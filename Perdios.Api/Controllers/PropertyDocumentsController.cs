using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.PropertyDocuments;
using Perdios.Application.PropertyDocuments.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class PropertyDocumentsController : ControllerBase
{
    private readonly IPropertyDocumentService _propertyDocumentService;
    private readonly IValidator<CreatePropertyDocumentRequestDto> _createValidator;
    private readonly IValidator<UpdatePropertyDocumentRequestDto> _updateValidator;

    public PropertyDocumentsController(
        IPropertyDocumentService propertyDocumentService,
        IValidator<CreatePropertyDocumentRequestDto> createValidator,
        IValidator<UpdatePropertyDocumentRequestDto> updateValidator)
    {
        _propertyDocumentService = propertyDocumentService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.PropertyDocumentsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PropertyDocumentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? category, CancellationToken cancellationToken)
    {
        var documents = await _propertyDocumentService.GetAllAsync(GetCurrentUserId(), category, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<PropertyDocumentDto>>.SuccessResponse(documents, "Property documents retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.PropertyDocumentsRead)]
    [ProducesResponseType(typeof(ApiResponse<PropertyDocumentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var document = await _propertyDocumentService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<PropertyDocumentDto>.SuccessResponse(document, "Property document retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.PropertyDocumentsCreate)]
    [ProducesResponseType(typeof(ApiResponse<PropertyDocumentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreatePropertyDocumentRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var document = await _propertyDocumentService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<PropertyDocumentDto>.SuccessResponse(document, "Property document created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.PropertyDocumentsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<PropertyDocumentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdatePropertyDocumentRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var document = await _propertyDocumentService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<PropertyDocumentDto>.SuccessResponse(document, "Property document updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.PropertyDocumentsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _propertyDocumentService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Property document deleted successfully"));
    }

    [HttpPost("{id:long}/attachments")]
    [Authorize(Policy = Permissions.PropertyDocumentsUpdate)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<DocumentAttachmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadAttachment(long id, IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var attachment = await _propertyDocumentService.UploadAttachmentAsync(
            GetCurrentUserId(), id, stream, file.FileName, file.ContentType, file.Length, cancellationToken);
        return Ok(ApiResponse<DocumentAttachmentDto>.SuccessResponse(attachment, "Attachment uploaded successfully"));
    }

    [HttpGet("{id:long}/attachments/{attachmentId:long}/download")]
    [Authorize(Policy = Permissions.PropertyDocumentsRead)]
    public async Task<IActionResult> DownloadAttachment(long id, long attachmentId, CancellationToken cancellationToken)
    {
        var (content, fileName, contentType) = await _propertyDocumentService.DownloadAttachmentAsync(
            GetCurrentUserId(), id, attachmentId, cancellationToken);
        return File(content, contentType, fileName);
    }

    [HttpDelete("{id:long}/attachments/{attachmentId:long}")]
    [Authorize(Policy = Permissions.PropertyDocumentsUpdate)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteAttachment(long id, long attachmentId, CancellationToken cancellationToken)
    {
        await _propertyDocumentService.DeleteAttachmentAsync(GetCurrentUserId(), id, attachmentId, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Attachment deleted successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
