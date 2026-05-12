namespace AirlineTicketSystem.Api.Dtos.Tickets;

public sealed record TicketDto(Guid Id, string Code, Guid ReservationId, Guid PassengerId, Guid FlightId, Guid TicketStatusId, DateTime IssuedAt, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
