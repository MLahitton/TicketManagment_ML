namespace AirlineTicketSystem.Api.Dtos.Tickets;

public sealed record UpdateTicketRequest(string Code, Guid ReservationId, Guid PassengerId, Guid FlightId, Guid TicketStatusId, DateTime IssuedAt, bool IsActive);
