using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateAircraftCommand(Guid Id, string TailNumber, Guid AircraftModelId, Guid AirlineId, int Capacity, bool IsActive) : IRequest<bool>;
