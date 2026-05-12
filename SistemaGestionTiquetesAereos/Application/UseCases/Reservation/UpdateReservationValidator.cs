using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationValidator : AbstractValidator<UpdateReservationCommand>
{
    public UpdateReservationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty();

        RuleFor(x => x.Code)
            .MaximumLength(30);

        RuleFor(x => x.ClientId)
            .NotEmpty();

        RuleFor(x => x.ReservationStatusId)
            .NotEmpty();

        RuleFor(x => x.ReservedAt)
            .NotEmpty();

    }
}
