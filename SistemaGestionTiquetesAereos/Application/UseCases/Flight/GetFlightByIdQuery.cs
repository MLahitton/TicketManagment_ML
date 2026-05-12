using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFlightByIdQuery(Guid Id) : IRequest<Flight>;
