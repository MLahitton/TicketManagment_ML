using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateTicketCommand(string Code, Guid ReservationId, Guid PassengerId, Guid FlightId, Guid TicketStatusId, DateTime IssuedAt) : IRequest<Guid>;
