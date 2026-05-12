using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCabinConfigurationsQuery : IRequest<IReadOnlyList<CabinConfiguration>>;
