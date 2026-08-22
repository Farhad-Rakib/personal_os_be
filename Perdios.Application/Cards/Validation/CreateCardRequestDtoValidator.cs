using FluentValidation;
using Perdios.Application.Cards.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.Cards.Validation;

public sealed class CreateCardRequestDtoValidator : AbstractValidator<CreateCardRequestDto>
{
    public CreateCardRequestDtoValidator()
    {
        RuleFor(x => x.CardNetwork).NotEmpty();
        RuleFor(x => x.CardType)
            .NotEmpty()
            .Must(t => t == CardType.Credit || t == CardType.Debit)
            .WithMessage("Card type must be Credit or Debit.");
        RuleFor(x => x.CardNumber).NotEmpty();
        RuleFor(x => x.Pin).NotEmpty();
        RuleFor(x => x.Cvv).NotEmpty();
        RuleFor(x => x.ExpiryMonth).InclusiveBetween(1, 12);
        RuleFor(x => x.ExpiryYear).InclusiveBetween(DateTime.UtcNow.Year, DateTime.UtcNow.Year + 30);
        RuleFor(x => x.CardholderName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}
