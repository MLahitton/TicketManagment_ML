using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateReservationPassengerValidator : AbstractValidator<CreateReservationPassengerCommand>
{
    public CreateReservationPassengerValidator()
    {
        RuleFor(x => x.ReservationId)
            .NotEmpty();

        RuleFor(x => x.PassengerId)
            .NotEmpty();

    }
}
