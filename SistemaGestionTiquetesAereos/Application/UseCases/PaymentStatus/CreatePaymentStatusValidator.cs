using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentStatusValidator : AbstractValidator<CreatePaymentStatusCommand>
{
    public CreatePaymentStatusValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
