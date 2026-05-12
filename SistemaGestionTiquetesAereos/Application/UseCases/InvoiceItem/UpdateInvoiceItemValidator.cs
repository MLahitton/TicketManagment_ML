using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateInvoiceItemValidator : AbstractValidator<UpdateInvoiceItemCommand>
{
    public UpdateInvoiceItemValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.InvoiceId)
            .NotEmpty();

        RuleFor(x => x.InvoiceItemTypeId)
            .NotEmpty();

        RuleFor(x => x.Description)
            .NotEmpty();

        RuleFor(x => x.Description)
            .MaximumLength(200);

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(0);

    }
}
