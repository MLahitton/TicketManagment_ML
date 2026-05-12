using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetSessionByIdQuery(Guid Id) : IRequest<Session>;
