using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateReservationStatusValidator : AbstractValidator<CreateReservationStatusCommand>
{
    public CreateReservationStatusValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
