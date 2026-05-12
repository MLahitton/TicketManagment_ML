namespace AirlineTicketSystem.Api.Dtos.Routes;

public sealed record UpdateRouteRequest(string Name, Guid OriginAirportId, Guid DestinationAirportId, bool IsActive);
