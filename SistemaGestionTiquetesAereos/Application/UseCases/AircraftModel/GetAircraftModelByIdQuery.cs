using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAircraftModelByIdQuery(Guid Id) : IRequest<AircraftModel>;
