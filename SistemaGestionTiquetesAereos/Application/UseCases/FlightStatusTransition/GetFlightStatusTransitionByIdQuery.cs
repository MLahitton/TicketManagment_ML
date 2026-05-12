using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFlightStatusTransitionByIdQuery(Guid Id) : IRequest<FlightStatusTransition>;
