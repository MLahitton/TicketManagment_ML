namespace AirlineTicketSystem.Api.Dtos.Routes;

public sealed record CreateRouteRequest(string Name, Guid OriginAirportId, Guid DestinationAirportId);
