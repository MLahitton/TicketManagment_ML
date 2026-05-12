using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateInvoiceItemTypeValidator : AbstractValidator<CreateInvoiceItemTypeCommand>
{
    public CreateInvoiceItemTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(80);

    }
}
