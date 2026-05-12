using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetReservationFlightByIdQuery(Guid Id) : IRequest<ReservationFlight>;
