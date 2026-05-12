using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCabinTypesQuery : IRequest<IReadOnlyList<CabinType>>;
