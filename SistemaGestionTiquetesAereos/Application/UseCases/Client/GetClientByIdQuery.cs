using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetClientByIdQuery(Guid Id) : IRequest<Client>;
