using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateRouteCommand(Guid Id, string Name, Guid OriginAirportId, Guid DestinationAirportId, bool IsActive) : IRequest<bool>;
