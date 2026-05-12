using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetRegionByIdQuery(Guid Id) : IRequest<Region>;
