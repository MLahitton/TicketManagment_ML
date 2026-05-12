using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateReservationFlightCommand(Guid ReservationId, Guid FlightId) : IRequest<Guid>;
