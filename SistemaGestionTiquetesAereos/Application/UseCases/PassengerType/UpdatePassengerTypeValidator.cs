using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePassengerTypeValidator : AbstractValidator<UpdatePassengerTypeCommand>
{
    public UpdatePassengerTypeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(60);

    }
}
