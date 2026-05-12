using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateReservationCommand(Guid Id, string Code, Guid ClientId, Guid ReservationStatusId, DateTime ReservedAt, bool IsActive) : IRequest<bool>;
