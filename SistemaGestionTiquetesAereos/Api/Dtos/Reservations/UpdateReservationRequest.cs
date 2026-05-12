namespace AirlineTicketSystem.Api.Dtos.Reservations;

public sealed record UpdateReservationRequest(string Code, Guid ClientId, Guid ReservationStatusId, DateTime ReservedAt, bool IsActive);
