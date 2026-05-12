using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateReservationPassengerCommand(Guid ReservationId, Guid PassengerId) : IRequest<Guid>;
