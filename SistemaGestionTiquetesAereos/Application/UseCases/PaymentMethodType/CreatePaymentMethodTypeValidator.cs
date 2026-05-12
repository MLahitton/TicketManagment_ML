using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentMethodTypeValidator : AbstractValidator<CreatePaymentMethodTypeCommand>
{
    public CreatePaymentMethodTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
