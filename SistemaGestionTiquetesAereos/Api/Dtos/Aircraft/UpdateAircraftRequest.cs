namespace AirlineTicketSystem.Api.Dtos.Aircraft;

public sealed record UpdateAircraftRequest(string TailNumber, Guid AircraftModelId, Guid AirlineId, int Capacity, bool IsActive);
