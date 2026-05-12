namespace AirlineTicketSystem.Api.Dtos.Fares;

public sealed record CreateFareRequest(Guid FlightId, Guid CabinTypeId, decimal BasePrice, string Currency);
