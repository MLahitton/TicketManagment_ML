using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCabinTypeByIdQuery(Guid Id) : IRequest<CabinType>;
