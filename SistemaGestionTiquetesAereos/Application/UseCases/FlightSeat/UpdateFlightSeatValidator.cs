using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightSeatValidator : AbstractValidator<UpdateFlightSeatCommand>
{
    public UpdateFlightSeatValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.SeatNumber)
            .NotEmpty();

        RuleFor(x => x.SeatNumber)
            .MaximumLength(10);

        RuleFor(x => x.SeatLocationTypeId)
            .NotEmpty();

        RuleFor(x => x.AvailabilityStatusId)
            .NotEmpty();

    }
}
