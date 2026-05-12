using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateFlightSeatCommand(Guid Id, Guid FlightId, string SeatNumber, Guid SeatLocationTypeId, Guid AvailabilityStatusId, bool IsActive) : IRequest<bool>;
