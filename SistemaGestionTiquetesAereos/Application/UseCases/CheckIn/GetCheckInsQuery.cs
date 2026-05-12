using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCheckInsQuery : IRequest<IReadOnlyList<CheckIn>>;
