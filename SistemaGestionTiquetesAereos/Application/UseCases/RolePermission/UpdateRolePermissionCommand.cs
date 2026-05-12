using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateRolePermissionCommand(Guid Id, Guid RoleId, Guid PermissionId, bool IsActive) : IRequest<bool>;
