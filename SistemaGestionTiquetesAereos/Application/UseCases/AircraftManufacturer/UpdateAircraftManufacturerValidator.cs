using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAircraftManufacturerValidator : AbstractValidator<UpdateAircraftManufacturerCommand>
{
    public UpdateAircraftManufacturerValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

    }
}
