using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateTicketStatusCommand(string Name) : IRequest<Guid>;
