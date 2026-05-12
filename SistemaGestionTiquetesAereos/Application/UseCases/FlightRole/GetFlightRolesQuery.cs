using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFlightRolesQuery : IRequest<IReadOnlyList<FlightRole>>;
