using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFlightRoleByIdQuery(Guid Id) : IRequest<FlightRole>;
