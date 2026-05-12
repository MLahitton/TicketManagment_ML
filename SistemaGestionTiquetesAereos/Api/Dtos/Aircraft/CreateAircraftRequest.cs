namespace AirlineTicketSystem.Api.Dtos.Aircraft;

public sealed record CreateAircraftRequest(string TailNumber, Guid AircraftModelId, Guid AirlineId, int Capacity);
