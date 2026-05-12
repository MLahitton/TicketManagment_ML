using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePassengerValidator : AbstractValidator<CreatePassengerCommand>
{
    public CreatePassengerValidator()
    {
        RuleFor(x => x.PersonId)
            .NotEmpty();

        RuleFor(x => x.PassengerTypeId)
            .NotEmpty();

    }
}
