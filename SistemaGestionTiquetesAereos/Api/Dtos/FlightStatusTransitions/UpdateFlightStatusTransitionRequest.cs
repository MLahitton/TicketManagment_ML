namespace AirlineTicketSystem.Api.Dtos.FlightStatusTransitions;

public sealed record UpdateFlightStatusTransitionRequest(Guid FlightId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt, bool IsActive);
