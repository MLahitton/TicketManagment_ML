using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetContinentByIdQuery(Guid Id) : IRequest<Continent>;
