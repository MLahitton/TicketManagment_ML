using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightStatusTransitionValidator : AbstractValidator<UpdateFlightStatusTransitionCommand>
{
    public UpdateFlightStatusTransitionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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
