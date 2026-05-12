using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationPassengerValidator : AbstractValidator<UpdateReservationPassengerCommand>
{
    public UpdateReservationPassengerValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.ReservationId)
            .NotEmpty();

        RuleFor(x => x.PassengerId)
            .NotEmpty();

    }
}
