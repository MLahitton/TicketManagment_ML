using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAirportAirlineValidator : AbstractValidator<UpdateAirportAirlineCommand>
{
    public UpdateAirportAirlineValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.AirportId)
            .NotEmpty();

        RuleFor(x => x.AirlineId)
            .NotEmpty();

    }
}
