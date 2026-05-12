using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateRouteStopValidator : AbstractValidator<CreateRouteStopCommand>
{
    public CreateRouteStopValidator()
    {
        RuleFor(x => x.RouteId)
            .NotEmpty();

        RuleFor(x => x.AirportId)
            .NotEmpty();

        RuleFor(x => x.StopOrder)
            .GreaterThan(0);

    }
}
