using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAirlineByIdQuery(Guid Id) : IRequest<Airline>;
