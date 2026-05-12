using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetReservationStatusTransitionByIdQuery(Guid Id) : IRequest<ReservationStatusTransition>;
