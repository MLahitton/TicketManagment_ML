namespace AirlineTicketSystem.Api.Dtos.ReservationStatusTransitions;

public sealed record CreateReservationStatusTransitionRequest(Guid ReservationId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt);
