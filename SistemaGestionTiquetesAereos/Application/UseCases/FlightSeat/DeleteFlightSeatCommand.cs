using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteFlightSeatCommand(Guid Id) : IRequest<bool>;
