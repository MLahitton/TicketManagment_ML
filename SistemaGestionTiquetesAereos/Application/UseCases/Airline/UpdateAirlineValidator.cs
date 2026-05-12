using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAirlineValidator : AbstractValidator<UpdateAirlineCommand>
{
    public UpdateAirlineValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(150);

        RuleFor(x => x.IataCode)
            .NotEmpty();

        RuleFor(x => x.IataCode)
            .MaximumLength(3);

    }
}
