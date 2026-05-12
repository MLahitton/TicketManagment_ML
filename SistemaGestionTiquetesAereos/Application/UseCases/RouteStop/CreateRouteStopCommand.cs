using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateRouteStopCommand(Guid RouteId, Guid AirportId, int StopOrder) : IRequest<Guid>;
