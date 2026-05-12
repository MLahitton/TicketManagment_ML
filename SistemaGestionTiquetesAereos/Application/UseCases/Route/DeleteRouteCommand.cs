using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteRouteCommand(Guid Id) : IRequest<bool>;
