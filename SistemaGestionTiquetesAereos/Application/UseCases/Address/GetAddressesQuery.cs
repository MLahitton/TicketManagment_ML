using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAddressesQuery : IRequest<IReadOnlyList<Address>>;
