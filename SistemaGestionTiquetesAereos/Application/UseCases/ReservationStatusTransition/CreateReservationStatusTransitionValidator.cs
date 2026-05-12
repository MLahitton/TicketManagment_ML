using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateReservationStatusTransitionValidator : AbstractValidator<CreateReservationStatusTransitionCommand>
{
    public CreateReservationStatusTransitionValidator()
    {
        RuleFor(x => x.ReservationId)
            .NotEmpty();

        RuleFor(x => x.FromStatusId)
            .NotEmpty();

        RuleFor(x => x.ToStatusId)
            .NotEmpty();

        RuleFor(x => x.ChangedAt)
            .NotEmpty();

    }
}
