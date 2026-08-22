using FluentValidation;
using Perdios.Application.Investments.Dtos;

namespace Perdios.Application.Investments.Validation;

public sealed class UpdateCurrentPriceRequestDtoValidator : AbstractValidator<UpdateCurrentPriceRequestDto>
{
    public UpdateCurrentPriceRequestDtoValidator()
    {
        RuleFor(x => x.CurrentUnitPrice).GreaterThanOrEqualTo(0);
    }
}
