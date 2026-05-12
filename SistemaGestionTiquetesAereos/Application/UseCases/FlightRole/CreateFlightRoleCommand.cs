using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateFlightRoleCommand(string Name) : IRequest<Guid>;
