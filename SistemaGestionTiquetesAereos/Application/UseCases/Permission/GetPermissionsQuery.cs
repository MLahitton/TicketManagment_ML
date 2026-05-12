using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPermissionsQuery : IRequest<IReadOnlyList<Permission>>;
