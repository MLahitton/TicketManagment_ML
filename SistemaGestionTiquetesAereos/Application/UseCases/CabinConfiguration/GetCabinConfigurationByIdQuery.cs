using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCabinConfigurationByIdQuery(Guid Id) : IRequest<CabinConfiguration>;
