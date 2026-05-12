using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateRouteCommand(string Name, Guid OriginAirportId, Guid DestinationAirportId) : IRequest<Guid>;
