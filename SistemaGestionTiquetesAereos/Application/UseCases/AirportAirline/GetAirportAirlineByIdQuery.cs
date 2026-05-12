using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAirportAirlineByIdQuery(Guid Id) : IRequest<AirportAirline>;
