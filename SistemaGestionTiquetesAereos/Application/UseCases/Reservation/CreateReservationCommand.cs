using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateReservationCommand(string Code, Guid ClientId, Guid ReservationStatusId, DateTime ReservedAt) : IRequest<Guid>;
