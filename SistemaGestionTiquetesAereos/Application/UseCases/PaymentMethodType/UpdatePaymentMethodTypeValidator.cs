using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePaymentMethodTypeValidator : AbstractValidator<UpdatePaymentMethodTypeCommand>
{
    public UpdatePaymentMethodTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
