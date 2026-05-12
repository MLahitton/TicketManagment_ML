using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPermissionByIdQuery(Guid Id) : IRequest<Permission>;
