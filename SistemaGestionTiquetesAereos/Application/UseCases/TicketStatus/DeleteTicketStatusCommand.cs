using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteTicketStatusCommand(Guid Id) : IRequest<bool>;
