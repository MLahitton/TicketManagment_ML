using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateTicketCommand(Guid Id, string Code, Guid ReservationId, Guid PassengerId, Guid FlightId, Guid TicketStatusId, DateTime IssuedAt, bool IsActive) : IRequest<bool>;
