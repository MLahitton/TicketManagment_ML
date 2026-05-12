namespace AirlineTicketSystem.Api.Dtos.Aircraft;

public sealed record AircraftDto(Guid Id, string TailNumber, Guid AircraftModelId, Guid AirlineId, int Capacity, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
