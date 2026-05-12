using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetReservationPassengerByIdQuery(Guid Id) : IRequest<ReservationPassenger>;
