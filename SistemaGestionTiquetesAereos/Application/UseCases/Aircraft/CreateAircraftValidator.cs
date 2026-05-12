using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAircraftValidator : AbstractValidator<CreateAircraftCommand>
{
    public CreateAircraftValidator()
    {
        RuleFor(x => x.TailNumber)
            .NotEmpty();

        RuleFor(x => x.TailNumber)
            .MaximumLength(20);

        RuleFor(x => x.AircraftModelId)
            .NotEmpty();

        RuleFor(x => x.AirlineId)
            .NotEmpty();

        RuleFor(x => x.Capacity)
            .GreaterThan(0);

    }
}
