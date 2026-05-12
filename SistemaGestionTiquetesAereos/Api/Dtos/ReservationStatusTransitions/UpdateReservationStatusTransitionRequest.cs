namespace AirlineTicketSystem.Api.Dtos.ReservationStatusTransitions;

public sealed record UpdateReservationStatusTransitionRequest(Guid ReservationId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt, bool IsActive);
