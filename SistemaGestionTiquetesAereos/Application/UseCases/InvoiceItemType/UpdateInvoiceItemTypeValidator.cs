using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateInvoiceItemTypeValidator : AbstractValidator<UpdateInvoiceItemTypeCommand>
{
    public UpdateInvoiceItemTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(80);

    }
}
