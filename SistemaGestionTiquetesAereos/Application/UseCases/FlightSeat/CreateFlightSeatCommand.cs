using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateFlightSeatCommand(Guid FlightId, string SeatNumber, Guid SeatLocationTypeId, Guid AvailabilityStatusId) : IRequest<Guid>;
