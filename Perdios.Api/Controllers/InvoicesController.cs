using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Invoices;
using Perdios.Application.Invoices.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;
    private readonly IValidator<CreateInvoiceRequestDto> _createValidator;
    private readonly IValidator<UpdateInvoiceRequestDto> _updateValidator;

    public InvoicesController(
        IInvoiceService invoiceService,
        IValidator<CreateInvoiceRequestDto> createValidator,
        IValidator<UpdateInvoiceRequestDto> updateValidator)
    {
        _invoiceService = invoiceService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.InvoicesRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<InvoiceDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var invoices = await _invoiceService.GetAllAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<InvoiceDto>>.SuccessResponse(invoices, "Invoices retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.InvoicesRead)]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(invoice, "Invoice retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.InvoicesCreate)]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var invoice = await _invoiceService.CreateAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(invoice, "Invoice created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.InvoicesUpdate)]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateInvoiceRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var invoice = await _invoiceService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(invoice, "Invoice updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.InvoicesDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _invoiceService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Invoice deleted successfully"));
    }

    [HttpGet("{id:long}/pdf")]
    [Authorize(Policy = Permissions.InvoicesRead)]
    public async Task<IActionResult> DownloadPdf(long id, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);
        var pdfBytes = await _invoiceService.GeneratePdfAsync(GetCurrentUserId(), id, cancellationToken);
        return File(pdfBytes, "application/pdf", $"{invoice.InvoiceNumber}.pdf");
    }

    [HttpPost("{id:long}/mark-paid")]
    [Authorize(Policy = Permissions.InvoicesUpdate)]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkPaid(long id, [FromBody] MarkPaidRequestDto request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceService.MarkPaidAsync(GetCurrentUserId(), id, request, cancellationToken);
        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(invoice, "Invoice marked as paid successfully"));
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("id") ?? User.FindFirst("userId");
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("User ID claim not found.");
        return userId;
    }
}
