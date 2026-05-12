using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAircraftModelValidator : AbstractValidator<UpdateAircraftModelCommand>
{
    public UpdateAircraftModelValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.AircraftManufacturerId)
            .NotEmpty();

    }
}
