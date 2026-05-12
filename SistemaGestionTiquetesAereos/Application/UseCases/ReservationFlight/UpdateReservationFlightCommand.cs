using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateReservationFlightCommand(Guid Id, Guid ReservationId, Guid FlightId, bool IsActive) : IRequest<bool>;
