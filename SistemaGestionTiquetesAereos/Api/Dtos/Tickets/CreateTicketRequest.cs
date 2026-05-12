namespace AirlineTicketSystem.Api.Dtos.Tickets;

public sealed record CreateTicketRequest(string Code, Guid ReservationId, Guid PassengerId, Guid FlightId, Guid TicketStatusId, DateTime IssuedAt);
