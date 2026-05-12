using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteReservationPassengerCommand(Guid Id) : IRequest<bool>;
