using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateRoleCommand(string Name) : IRequest<Guid>;
