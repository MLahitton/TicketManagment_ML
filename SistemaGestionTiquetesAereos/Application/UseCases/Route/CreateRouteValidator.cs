using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRouteValidator : AbstractValidator<CreateRouteCommand>
{
    public CreateRouteValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Name)
            .MaximumLength(120);

        RuleFor(x => x.OriginAirportId)
            .NotEmpty();

        RuleFor(x => x.DestinationAirportId)
            .NotEmpty();

    }
}
