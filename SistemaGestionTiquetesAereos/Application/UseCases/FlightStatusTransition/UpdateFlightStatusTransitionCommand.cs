using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateFlightStatusTransitionCommand(Guid Id, Guid FlightId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt, bool IsActive) : IRequest<bool>;
