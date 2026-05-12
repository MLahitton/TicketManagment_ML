using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAircraftManufacturerValidator : AbstractValidator<CreateAircraftManufacturerCommand>
{
    public CreateAircraftManufacturerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

    }
}
