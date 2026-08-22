using FluentValidation;
using Perdios.Application.Invoices.Dtos;

namespace Perdios.Application.Invoices.Validation;

public sealed class CreateInvoiceLineItemRequestDtoValidator : AbstractValidator<CreateInvoiceLineItemRequestDto>
{
    public CreateInvoiceLineItemRequestDtoValidator()
    {
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
    }
}
