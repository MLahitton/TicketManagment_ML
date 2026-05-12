using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentMethodValidator : AbstractValidator<CreatePaymentMethodCommand>
{
    public CreatePaymentMethodValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty();

        RuleFor(x => x.PaymentMethodTypeId)
            .NotEmpty();

        RuleFor(x => x.LastFour)
            .NotEmpty();

        RuleFor(x => x.LastFour)
            .MaximumLength(4);

    }
}
