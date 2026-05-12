namespace AirlineTicketSystem.Api.Dtos.FlightStatusTransitions;

public sealed record CreateFlightStatusTransitionRequest(Guid FlightId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt);
