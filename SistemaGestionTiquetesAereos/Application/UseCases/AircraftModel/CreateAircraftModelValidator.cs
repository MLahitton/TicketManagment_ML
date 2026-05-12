using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAircraftModelValidator : AbstractValidator<CreateAircraftModelCommand>
{
    public CreateAircraftModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.AircraftManufacturerId)
            .NotEmpty();

    }
}
