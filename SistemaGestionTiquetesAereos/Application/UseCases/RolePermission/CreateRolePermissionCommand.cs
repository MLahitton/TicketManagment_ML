using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateRolePermissionCommand(Guid RoleId, Guid PermissionId) : IRequest<Guid>;
