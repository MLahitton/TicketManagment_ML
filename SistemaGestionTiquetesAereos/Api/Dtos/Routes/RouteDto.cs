namespace AirlineTicketSystem.Api.Dtos.Routes;

public sealed record RouteDto(Guid Id, string Name, Guid OriginAirportId, Guid DestinationAirportId, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
