using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateCabinConfigurationValidator : AbstractValidator<CreateCabinConfigurationCommand>
{
    public CreateCabinConfigurationValidator()
    {
        RuleFor(x => x.AircraftId)
            .NotEmpty();

        RuleFor(x => x.CabinTypeId)
            .NotEmpty();

        RuleFor(x => x.SeatCount)
            .GreaterThan(0);

    }
}
