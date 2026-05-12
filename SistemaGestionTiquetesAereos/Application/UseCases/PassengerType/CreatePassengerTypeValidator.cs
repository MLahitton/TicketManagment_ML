using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePassengerTypeValidator : AbstractValidator<CreatePassengerTypeCommand>
{
    public CreatePassengerTypeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
