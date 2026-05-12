using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteReservationFlightCommand(Guid Id) : IRequest<bool>;
