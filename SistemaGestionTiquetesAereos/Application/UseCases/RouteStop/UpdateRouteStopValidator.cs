using FluentValidation;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateRouteStopValidator : AbstractValidator<UpdateRouteStopCommand>
{
    public UpdateRouteStopValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.RouteId)
            .NotEmpty();

        RuleFor(x => x.AirportId)
            .NotEmpty();

        RuleFor(x => x.StopOrder)
            .GreaterThan(0);

    }
}
