using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetReservationStatusByIdQuery(Guid Id) : IRequest<ReservationStatus>;
