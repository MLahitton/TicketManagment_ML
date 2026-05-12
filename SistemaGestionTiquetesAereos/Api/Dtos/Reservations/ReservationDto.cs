namespace AirlineTicketSystem.Api.Dtos.Reservations;

public sealed record ReservationDto(Guid Id, string Code, Guid ClientId, Guid ReservationStatusId, DateTime ReservedAt, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
