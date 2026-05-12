using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetTicketStatusesQuery : IRequest<IReadOnlyList<TicketStatus>>;
