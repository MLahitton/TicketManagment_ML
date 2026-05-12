using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePaymentMethodValidator : AbstractValidator<UpdatePaymentMethodCommand>
{
    public UpdatePaymentMethodValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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
