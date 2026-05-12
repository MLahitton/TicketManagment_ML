using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationFlightValidator : AbstractValidator<UpdateReservationFlightCommand>
{
    public UpdateReservationFlightValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.ReservationId)
            .NotEmpty();

        RuleFor(x => x.FlightId)
            .NotEmpty();

    }
}
