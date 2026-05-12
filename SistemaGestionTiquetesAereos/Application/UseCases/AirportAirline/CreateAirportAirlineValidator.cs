using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAirportAirlineValidator : AbstractValidator<CreateAirportAirlineCommand>
{
    public CreateAirportAirlineValidator()
    {
        RuleFor(x => x.AirportId)
            .NotEmpty();

        RuleFor(x => x.AirlineId)
            .NotEmpty();

    }
}
