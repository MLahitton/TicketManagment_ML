using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateTicketValidator : AbstractValidator<UpdateTicketCommand>
{
    public UpdateTicketValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty();

        RuleFor(x => x.Code)
            .MaximumLength(30);

        RuleFor(x => x.ReservationId)
            .NotEmpty();

        RuleFor(x => x.PassengerId)
            .NotEmpty();

        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.TicketStatusId)
            .NotEmpty();

        RuleFor(x => x.IssuedAt)
            .NotEmpty();

    }
}
