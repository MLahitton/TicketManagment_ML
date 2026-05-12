using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteRouteStopCommand(Guid Id) : IRequest<bool>;
