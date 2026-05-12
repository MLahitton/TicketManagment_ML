using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightValidator : AbstractValidator<UpdateFlightCommand>
{
    public UpdateFlightValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.FlightCode)
            .NotEmpty();

        RuleFor(x => x.FlightCode)
            .MaximumLength(10);

        RuleFor(x => x.AirlineId)
            .NotEmpty();

        RuleFor(x => x.RouteId)
            .NotEmpty();

        RuleFor(x => x.AircraftId)
            .NotEmpty();

        RuleFor(x => x.DepartureDate)
            .NotEmpty();

        RuleFor(x => x.EstimatedArrivalDate)
            .NotEmpty();

        RuleFor(x => x.TotalCapacity)
            .GreaterThan(0);

        RuleFor(x => x.AvailableSeats)
            .GreaterThan(0);

        RuleFor(x => x.FlightStatusId)
            .NotEmpty();

    }
}
