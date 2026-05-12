using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAircraftValidator : AbstractValidator<UpdateAircraftCommand>
{
    public UpdateAircraftValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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
