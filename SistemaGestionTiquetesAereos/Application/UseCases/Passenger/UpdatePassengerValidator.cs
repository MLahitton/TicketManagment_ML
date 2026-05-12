using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePassengerValidator : AbstractValidator<UpdatePassengerCommand>
{
    public UpdatePassengerValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.PersonId)
            .NotEmpty();

        RuleFor(x => x.PassengerTypeId)
            .NotEmpty();

    }
}
