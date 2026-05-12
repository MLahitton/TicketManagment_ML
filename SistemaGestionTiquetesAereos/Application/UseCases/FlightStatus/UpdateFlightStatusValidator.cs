using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightStatusValidator : AbstractValidator<UpdateFlightStatusCommand>
{
    public UpdateFlightStatusValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
