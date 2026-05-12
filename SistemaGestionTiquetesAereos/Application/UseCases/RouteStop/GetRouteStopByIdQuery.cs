using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetRouteStopByIdQuery(Guid Id) : IRequest<RouteStop>;
