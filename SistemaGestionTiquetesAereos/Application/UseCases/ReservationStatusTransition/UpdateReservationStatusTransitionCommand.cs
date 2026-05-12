using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateReservationStatusTransitionCommand(Guid Id, Guid ReservationId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt, bool IsActive) : IRequest<bool>;
