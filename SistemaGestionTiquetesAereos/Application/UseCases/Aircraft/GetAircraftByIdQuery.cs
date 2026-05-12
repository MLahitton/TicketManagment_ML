using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAircraftByIdQuery(Guid Id) : IRequest<Aircraft>;
