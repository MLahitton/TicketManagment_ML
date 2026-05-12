namespace AirlineTicketSystem.Api.Dtos.Fares;

public sealed record UpdateFareRequest(Guid FlightId, Guid CabinTypeId, decimal BasePrice, string Currency, bool IsActive);
