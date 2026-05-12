namespace AirlineTicketSystem.Api.Dtos.Reservations;

public sealed record CreateReservationRequest(string Code, Guid ClientId, Guid ReservationStatusId, DateTime ReservedAt);
