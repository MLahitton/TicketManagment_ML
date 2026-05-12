using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAirportsQuery : IRequest<IReadOnlyList<Airport>>;
