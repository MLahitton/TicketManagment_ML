namespace AirlineTicketSystem.Api.Dtos.FlightStatusTransitions;

public sealed record FlightStatusTransitionDto(Guid Id, Guid FlightId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
