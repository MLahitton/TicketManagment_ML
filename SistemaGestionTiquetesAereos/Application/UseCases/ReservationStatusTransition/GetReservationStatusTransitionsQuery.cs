using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetReservationStatusTransitionsQuery : IRequest<IReadOnlyList<ReservationStatusTransition>>;
