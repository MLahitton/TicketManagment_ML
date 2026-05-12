using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetRolePermissionByIdQuery(Guid Id) : IRequest<RolePermission>;
