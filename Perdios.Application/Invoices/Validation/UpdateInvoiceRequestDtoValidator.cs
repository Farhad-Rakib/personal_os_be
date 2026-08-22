using FluentValidation;
using Perdios.Application.Invoices.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.Invoices.Validation;

public sealed class UpdateInvoiceRequestDtoValidator : AbstractValidator<UpdateInvoiceRequestDto>
{
    public UpdateInvoiceRequestDtoValidator()
    {
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.InvoiceNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.IssueDate).NotEmpty();
        RuleFor(x => x.DueDate).GreaterThanOrEqualTo(x => x.IssueDate).WithMessage("Due date must be on or after the issue date.");
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s == InvoiceStatus.Draft || s == InvoiceStatus.Sent || s == InvoiceStatus.Paid)
            .WithMessage("Status must be Draft, Sent, or Paid.");
        RuleFor(x => x.LineItems).NotEmpty().WithMessage("At least one line item is required.");
        RuleForEach(x => x.LineItems).SetValidator(new CreateInvoiceLineItemRequestDtoValidator());
    }
}
