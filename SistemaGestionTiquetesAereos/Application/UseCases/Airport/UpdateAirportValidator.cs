using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAirportValidator : AbstractValidator<UpdateAirportCommand>
{
    public UpdateAirportValidator()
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

        RuleFor(x => x.IcaoCode)
            .NotEmpty();

        RuleFor(x => x.IcaoCode)
            .MaximumLength(4);

        RuleFor(x => x.CityId)
            .NotEmpty();

    }
}
