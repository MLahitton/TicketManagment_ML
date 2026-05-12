using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAirlineValidator : AbstractValidator<CreateAirlineCommand>
{
    public CreateAirlineValidator()
    {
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
