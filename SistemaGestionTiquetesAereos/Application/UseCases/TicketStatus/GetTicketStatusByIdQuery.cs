using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetTicketStatusByIdQuery(Guid Id) : IRequest<TicketStatus>;
