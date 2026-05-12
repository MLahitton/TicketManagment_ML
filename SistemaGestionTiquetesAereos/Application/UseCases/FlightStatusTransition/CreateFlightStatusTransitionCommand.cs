using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateFlightStatusTransitionCommand(Guid FlightId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt) : IRequest<Guid>;
