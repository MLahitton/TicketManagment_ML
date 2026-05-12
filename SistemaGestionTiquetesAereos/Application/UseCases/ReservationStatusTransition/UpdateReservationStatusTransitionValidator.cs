using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationStatusTransitionValidator : AbstractValidator<UpdateReservationStatusTransitionCommand>
{
    public UpdateReservationStatusTransitionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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
