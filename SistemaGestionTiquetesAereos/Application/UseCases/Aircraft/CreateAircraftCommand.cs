using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateAircraftCommand(string TailNumber, Guid AircraftModelId, Guid AirlineId, int Capacity) : IRequest<Guid>;
