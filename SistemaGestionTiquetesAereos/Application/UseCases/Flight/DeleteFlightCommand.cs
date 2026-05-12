using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteFlightCommand(Guid Id) : IRequest<bool>;
