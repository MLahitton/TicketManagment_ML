using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateInvoiceValidator : AbstractValidator<UpdateInvoiceCommand>
{
    public UpdateInvoiceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.ReservationId)
            .NotEmpty();

        RuleFor(x => x.InvoiceNumber)
            .NotEmpty();

        RuleFor(x => x.InvoiceNumber)
            .MaximumLength(30);

        RuleFor(x => x.TotalAmount)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Currency)
            .NotEmpty();

        RuleFor(x => x.Currency)
            .MaximumLength(3);

        RuleFor(x => x.IssuedAt)
            .NotEmpty();

    }
}
