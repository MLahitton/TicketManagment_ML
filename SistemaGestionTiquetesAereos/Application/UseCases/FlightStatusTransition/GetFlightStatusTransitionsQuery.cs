using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFlightStatusTransitionsQuery : IRequest<IReadOnlyList<FlightStatusTransition>>;
