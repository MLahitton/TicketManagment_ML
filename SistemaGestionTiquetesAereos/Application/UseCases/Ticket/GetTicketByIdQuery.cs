using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetTicketByIdQuery(Guid Id) : IRequest<Ticket>;
