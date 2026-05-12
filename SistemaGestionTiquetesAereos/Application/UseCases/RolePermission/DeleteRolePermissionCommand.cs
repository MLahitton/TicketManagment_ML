using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteRolePermissionCommand(Guid Id) : IRequest<bool>;
