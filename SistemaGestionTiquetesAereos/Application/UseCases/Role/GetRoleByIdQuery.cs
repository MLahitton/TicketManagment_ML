using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetRoleByIdQuery(Guid Id) : IRequest<Role>;
