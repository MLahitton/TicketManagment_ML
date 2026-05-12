using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFlightAssignmentByIdQuery(Guid Id) : IRequest<FlightAssignment>;
