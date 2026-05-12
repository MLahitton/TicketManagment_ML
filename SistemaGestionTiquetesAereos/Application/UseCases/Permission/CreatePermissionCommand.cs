using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePermissionCommand(string Name) : IRequest<Guid>;
