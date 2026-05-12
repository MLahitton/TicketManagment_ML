using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFlightStatusByIdQuery(Guid Id) : IRequest<FlightStatus>;
