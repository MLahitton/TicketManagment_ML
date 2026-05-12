using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationStatusValidator : AbstractValidator<UpdateReservationStatusCommand>
{
    public UpdateReservationStatusValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
