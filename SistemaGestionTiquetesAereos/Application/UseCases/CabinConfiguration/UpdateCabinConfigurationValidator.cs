using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCabinConfigurationValidator : AbstractValidator<UpdateCabinConfigurationCommand>
{
    public UpdateCabinConfigurationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.AircraftId)
            .NotEmpty();

        RuleFor(x => x.CabinTypeId)
            .NotEmpty();

        RuleFor(x => x.SeatCount)
            .GreaterThan(0);

    }
}
