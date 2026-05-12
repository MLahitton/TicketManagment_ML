using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightStatusValidator : AbstractValidator<CreateFlightStatusCommand>
{
    public CreateFlightStatusValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
