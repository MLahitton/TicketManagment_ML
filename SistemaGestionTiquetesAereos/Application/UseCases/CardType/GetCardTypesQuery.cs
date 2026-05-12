using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCardTypesQuery : IRequest<IReadOnlyList<CardType>>;
