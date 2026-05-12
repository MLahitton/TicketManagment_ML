namespace AirlineTicketSystem.Api.Dtos.Fares;

public sealed record FareDto(Guid Id, Guid FlightId, Guid CabinTypeId, decimal BasePrice, string Currency, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
