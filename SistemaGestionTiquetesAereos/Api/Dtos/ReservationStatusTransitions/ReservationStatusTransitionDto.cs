namespace AirlineTicketSystem.Api.Dtos.ReservationStatusTransitions;

public sealed record ReservationStatusTransitionDto(Guid Id, Guid ReservationId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
