using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.InvoiceId)
            .NotEmpty();

        RuleFor(x => x.PaymentMethodId)
            .NotEmpty();

        RuleFor(x => x.PaymentStatusId)
            .NotEmpty();

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.PaidAt)
            .NotEmpty();

    }
}
