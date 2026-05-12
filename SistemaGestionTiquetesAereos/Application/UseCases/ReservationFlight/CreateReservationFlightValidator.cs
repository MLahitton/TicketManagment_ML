using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateReservationFlightValidator : AbstractValidator<CreateReservationFlightCommand>
{
    public CreateReservationFlightValidator()
    {
        RuleFor(x => x.ReservationId)
            .NotEmpty();

        RuleFor(x => x.FlightId)
            .NotEmpty();

    }
}
