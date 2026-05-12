using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightStatusTransitionValidator : AbstractValidator<CreateFlightStatusTransitionCommand>
{
    public CreateFlightStatusTransitionValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.FromStatusId)
            .NotEmpty();

        RuleFor(x => x.ToStatusId)
            .NotEmpty();

        RuleFor(x => x.ChangedAt)
            .NotEmpty();

    }
}
