using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPassengerTypesQuery : IRequest<IReadOnlyList<PassengerType>>;
