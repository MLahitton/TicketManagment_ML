using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateReservationStatusTransitionCommand(Guid ReservationId, Guid FromStatusId, Guid ToStatusId, DateTime ChangedAt) : IRequest<Guid>;
